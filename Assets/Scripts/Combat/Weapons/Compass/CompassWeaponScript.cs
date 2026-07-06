using System.Collections.Generic;
using Kit.Camera;
using Kit.UI;
using Kit.Weapons;
using UnityEngine;

public class CompassWeaponScript : WeaponScript
{
    public static string WeaponName => "Compass";

    [SerializeField]
    private GameObject _pointerPrefab;
    [SerializeField]
    private float _edgeInsetPercentage = 0.02f;  // Percentage of screen height
    [SerializeField]
    private float _worldToRealMeterMultiplier = 1.2f;

    private readonly Dictionary<GameObject, CompassArrowScript> _objectToPointerDictionary = new();

    public override void OnSetCurrent(bool isCurrentWeapon)
    {
        base.OnSetCurrent(isCurrentWeapon);

        if (isCurrentWeapon == false)
        {
            foreach (CompassArrowScript pointer in _objectToPointerDictionary.Values)
            {
                pointer.gameObject.SetActive(false);
            }
        }
    }

    public override void CurrentWeaponUpdate()
    {
        base.CurrentWeaponUpdate();

        List<ICompassable> behaviours = new();
        behaviours.AddRange(MainScript.Instance.ArtifactAdderScripts);
        behaviours.AddRange(MainScript.Instance.AbilityAdderScripts);

        Camera mainCamera = CameraScript.Main.Camera;

        foreach (ICompassable behaviour in behaviours)
        {
            GameObject target = behaviour.gameObject;

            if (target.activeSelf == false || behaviour.enabled == false)
            {
                if (_objectToPointerDictionary.TryGetValue(target, out CompassArrowScript p0))
                {
                    p0.gameObject.SetActive(false);
                }

                continue;
            }

            CompassArrowScript pointerScript = GetOrCreatePointer(target);
            // Default on; we may disable depending on visibility
            pointerScript.gameObject.SetActive(true);

            // 1) If the object is visible in the camera, hide pointer
            if (IsWorldObjectVisibleByCamera(behaviour, mainCamera))
            {
                pointerScript.gameObject.SetActive(false);
                continue;
            }

            // 2) Compute projected positions and decide mode
            Vector2 camProj = CompassPositionCorrectionSystem.Instance.GetCorrectedPosition(mainCamera.transform.position);
            Vector2 tgtProj = CompassPositionCorrectionSystem.Instance.GetCorrectedPosition(target.transform.position);

            // Screen-space test for “projected inside”
            bool isProjectedInside = IsProjectedInsideView2D(tgtProj);

            if (isProjectedInside)
            {
                // Inside-view occluded: show down arrow above projected position, bobbing
                HandleInsideView(pointerScript, tgtProj);
                continue;
            }

            // 3) Else: standard edge-arrow behavior
            HandleEdgeArrow(pointerScript, camProj, tgtProj);
        }
    }

    private CompassArrowScript GetOrCreatePointer(GameObject target)
    {
        if (_objectToPointerDictionary.TryGetValue(target, out CompassArrowScript compassArrowScript))
        {
            return compassArrowScript;
        }

        GameObject instance = UICanvasScript.CreateElement(_pointerPrefab, CompassArrowParentScript.Instance.transform);
        var script = instance.GetComponent<CompassArrowScript>();
        _objectToPointerDictionary.Add(target, script);
        return script;
    }

    private bool IsWorldObjectVisibleByCamera(ICompassable compassable, Camera cam)
    {
        SpriteRenderer renderer = compassable.SpriteRenderer;

        if (renderer.isVisible)
        {
            return true;
        }

        Vector3 worldPos = compassable.transform.position;
        Vector3 viewPos = cam.WorldToViewportPoint(worldPos);

        if (viewPos.z <= 0f) return false; // behind camera
        if (viewPos.x < 0f || viewPos.x > 1f || viewPos.y < 0f || viewPos.y > 1f) return false;

        return true;
    }

    private float GetPixelInset()
    {
        return _edgeInsetPercentage * Screen.height;
    }

    private bool IsProjectedInsideView2D(Vector2 targetProjected)
    {
        Camera mainCamera = CameraScript.Main.Camera;
        Vector3 worldLikePoint = new Vector3(targetProjected.x, targetProjected.y, 0f);

        Vector3 screenPos = mainCamera.WorldToScreenPoint(worldLikePoint);

        if (screenPos.z <= 0f)
            return false;

        // Use the inner rectangle (respecting inset) to define "inside view"
        float pixelInset = GetPixelInset();
        Rect inner = new Rect(
            x: pixelInset,
            y: pixelInset,
            width: Screen.width - 2f * pixelInset,
            height: Screen.height - 2f * pixelInset
        );

        return inner.Contains(new Vector2(screenPos.x, screenPos.y));
    }

    private void HandleInsideView(CompassArrowScript pointerScript, Vector2 targetProjected)
    {
        pointerScript.SetInsideViewMode(true);

        // Convert projected/world position to screen
        Camera mainCamera = CameraScript.Main.Camera;
        Vector3 worldLikePoint = new Vector3(targetProjected.x, targetProjected.y, 0f);
        Vector3 screenPos3 = mainCamera.WorldToScreenPoint(worldLikePoint);

        // Place the pointer at target’s screen position, slightly above
        Vector2 finalScreenPos = new Vector2(screenPos3.x, screenPos3.y);

        float scale = UICanvasScript.Canvas.scaleFactor;
        Vector2 canvasLocalPos = (finalScreenPos - (Vector2)UICanvasScript.Canvas.transform.position) / scale;

        pointerScript.SetBaseLocalPosition(canvasLocalPos);

        float depth = CompassPositionCorrectionSystem.Instance.GetCorrectedDepth(targetProjected);
        pointerScript.UpdateInsideViewText(depth);
    }

    private void HandleEdgeArrow(CompassArrowScript pointerScript, Vector2 cameraProjectedPosition, Vector2 targetProjectedPosition)
    {
        pointerScript.SetInsideViewMode(false);

        Vector2 direction = (targetProjectedPosition - cameraProjectedPosition).normalized;
        float distance = Vector2.Distance(cameraProjectedPosition, targetProjectedPosition) * _worldToRealMeterMultiplier;

        if (direction == Vector2.zero)
        {
            direction = Vector2.up;
        }

        pointerScript.UpdateArrowDirection(direction);
        pointerScript.UpdateDistanceText(distance);
        pointerScript.SetDepth(distance);

        RectTransform pointerRectTransform = pointerScript.GetComponent<RectTransform>();

        Vector2 screenCenter = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
        float pixelInset = GetPixelInset();
        float inset = pointerRectTransform.sizeDelta.x * 0.5f + pixelInset;
        float halfW = screenCenter.x - inset;
        float halfH = screenCenter.y - inset;

        float slope = direction.y / direction.x;
        Vector2 edgeOffset;

        if (Mathf.Abs(direction.x) > 0.0001f)
        {
            float x = halfW * Mathf.Sign(direction.x);
            float y = x * slope;

            if (Mathf.Abs(y) <= halfH)
            {
                edgeOffset = new Vector2(x, y);
            }
            else
            {
                float y2 = halfH * Mathf.Sign(direction.y);
                edgeOffset = new Vector2(y2 / slope, y2);
            }
        }
        else
        {
            edgeOffset = new Vector2(0, halfH * Mathf.Sign(direction.y));
        }

        Vector2 finalScreenPos = screenCenter + edgeOffset;

        float scale = UICanvasScript.Canvas.scaleFactor;
        Vector2 canvasLocalPos = (finalScreenPos - (Vector2)UICanvasScript.Canvas.transform.position) / scale;

        pointerRectTransform.localPosition = new Vector3(canvasLocalPos.x, canvasLocalPos.y, pointerRectTransform.localPosition.z);
    }
}
