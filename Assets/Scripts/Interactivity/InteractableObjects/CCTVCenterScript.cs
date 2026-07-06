using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Kit.Controls;
using Kit.Camera;
using Kit.Effects;
using Kit.UI;
using Kit.Interaction;
using FunkyCode;

public class CCTVCenterScript : GLKeyInteractableObjectScript
{
    [Header("Main variables")]
    public int computerCameraTag;

    public List<ClosedCurcuitCameraScript> closedCurcuitCameraScripts = new List<ClosedCurcuitCameraScript>();

    public List<ClosedCurcuitCameraScript> ReturnNotBrokenClosedCurcuitCameraScripts()
    {
        List<ClosedCurcuitCameraScript> result = new List<ClosedCurcuitCameraScript>();

        for (int i = 0; i < closedCurcuitCameraScripts.Count; i++)
        {
            if (closedCurcuitCameraScripts[i].cameraMode != CameraMode.Broken)
            {
                result.Add(closedCurcuitCameraScripts[i]);
            }
        }

        return result;
    }

    public int currentCameraKey = 0;
    private bool isActive = false;

    protected override void Start()
    {
        base.Start();

        for (int i = 0; i < closedCurcuitCameraScripts.Count; i++)
        {
            closedCurcuitCameraScripts[i].cameraTag = 100 + i;
        }
    }

    private bool isBeingUsed = false;

    public void SetIsBeingUsed()
    {
        isBeingUsed = true;

        List<ClosedCurcuitCameraScript> notBrokenClosedCurcuitCameraScripts = ReturnNotBrokenClosedCurcuitCameraScripts();

        for (int i = 0; i < notBrokenClosedCurcuitCameraScripts.Count; i++)
        {
            notBrokenClosedCurcuitCameraScripts[i].cameraMode = CameraMode.Green;
        }
    }

    public override bool IsInteractivityBlocked()
    {
        if ((PlayerScript.Instance.PlayerActionState != PlayerActionState.Normal) ||
            PlayerScript.Instance.PlayerPositionState is PlayerPositionState.InHideout or PlayerPositionState.InVentilation ||
            PlayerScript.Instance.IsTransportingHumanoid)
        {
            return true;
        }

        return base.IsInteractivityBlocked();
    }

    protected override void Action(InteractorScript interactorScript)
    {
        base.Action(interactorScript);

        Enable();
    }

    public void Enable()
    {
        if (isActive && (PlayerScript.Instance.FrozenState == FrozenState.AtCCTVCenter))
        {
            return;
        }

        if (closedCurcuitCameraScripts.Count == 0)
        {
            return;
        }

        PlayerScript.Instance.SetFrozenState(FrozenState.AtCCTVCenter);
        isActive = true;

        TrySetCameraKey(0);
    }

    public void Disable()
    {
        PlayerScript.Instance.SetFrozenState(FrozenState.None);
        isActive = false;

        for (int i = 0; i < closedCurcuitCameraScripts.Count; i++)
        {
            closedCurcuitCameraScripts[i].cameraView.enabled = false;
        }

        EffectsScript.Instance.BlackScreenTransition.Play();
    }

    private void UpdateInput()
    {
        if (ControlsScript.UIControls.BindWithName("Cancel").Down)
        {
            Disable();
        }

        if (ControlsScript.UIControls.StickWithName("Movement").West.Down)
        {
            if (currentCameraKey <= 0)
            {
                TrySetCameraKey(closedCurcuitCameraScripts.Count);
            }
            else
            {
                TrySetCameraKey(currentCameraKey - 1);
            }
        }

        if (ControlsScript.UIControls.StickWithName("Movement").East.Down)
        {
            if (currentCameraKey >= closedCurcuitCameraScripts.Count)
            {
                TrySetCameraKey(0);
            }
            else
            {
                TrySetCameraKey(currentCameraKey + 1);
            }
        }

        //TODO // Mouse or smth?
    }

    private void TrySetCameraKey(int cameraKey)
    {
        if (cameraKey > closedCurcuitCameraScripts.Count)
        {
            return;
        }

        currentCameraKey = cameraKey;

        ShowChosenCamera();
    }

    private void ShowChosenCamera()
    {
        CameraScript.Main.Camera.enabled = false;

        // Setting cameras' activity

        if (currentCameraKey == 0)
        {
            for (int i = 0; i < closedCurcuitCameraScripts.Count; i++)
            {
                closedCurcuitCameraScripts[i].cameraView.rect = RectForScreen(i, closedCurcuitCameraScripts.Count);
                closedCurcuitCameraScripts[i].cameraView.enabled = true;
            }
        }
        else
        {
            for (int i = 0; i < closedCurcuitCameraScripts.Count; i++)
            {
                closedCurcuitCameraScripts[i].cameraView.enabled = false;
            }

            closedCurcuitCameraScripts[currentCameraKey - 1].cameraView.rect = new Rect(0.2f, 0.2f, 0.6f, 0.6f);
            closedCurcuitCameraScripts[currentCameraKey - 1].cameraView.enabled = true;

            CameraSettings[] newCameraSettings = new CameraSettings[1];
            newCameraSettings[0] = new CameraSettings();
            newCameraSettings[0].cameraType = CameraSettings.CameraType.Custom;
            newCameraSettings[0].customCamera = closedCurcuitCameraScripts[currentCameraKey - 1].cameraView;

            // LightingSystemCameraScript.Instance.LightingManager.cameraSettings = newCameraSettings;

            foreach (Transform transform in LightingSystemCameraScript.Instance.LightingManager.transform)
            {
                DestroyImmediate(transform.gameObject);
            }

            // LightingSystemCameraScript.Instance.LightingManager.Initialize();

            LightingManager2D.Get();
            // LightingMainBuffer2D.ForceUpdate();
        }
    }

    private void Update()
    {
        if (isActive == false)
        {
            return;
        }

        if (isActive && (PlayerScript.Instance.FrozenState != FrozenState.AtCCTVCenter))
        {
            Disable();
        }

        UpdateInput();
    }

    private void LateUpdate()
    {
        List<ClosedCurcuitCameraScript> notBrokenClosedCurcuitCameraScripts = ReturnNotBrokenClosedCurcuitCameraScripts();

        if (isBeingUsed == false)
        {
            for (int i = 0; i < notBrokenClosedCurcuitCameraScripts.Count; i++)
            {
                notBrokenClosedCurcuitCameraScripts[i].cameraMode = CameraMode.Inactive;
            }
        }

        isBeingUsed = false;
    }

    private Rect RectForScreen(int screenI, int camerasCount)
    {
        if (screenI == 0)
        {
            return new Rect(0.1f, 0.1f, 0.2f, 0.2f);
        }
        else if (screenI == 1)
        {
            return new Rect(0.1f, 0.4f, 0.2f, 0.2f);
        }
        else if (screenI == 2)
        {
            return new Rect(0.1f, 0.7f, 0.2f, 0.2f);
        }
        else if (screenI == 3)
        {
            return new Rect(0.4f, 0.1f, 0.2f, 0.2f);
        }
        else if (screenI == 4)
        {
            return new Rect(0.4f, 0.4f, 0.2f, 0.2f);
        }
        else if (screenI == 5)
        {
            return new Rect(0.4f, 0.7f, 0.2f, 0.2f);
        }
        else if (screenI == 6)
        {
            return new Rect(0.7f, 0.1f, 0.2f, 0.2f);
        }
        else if (screenI == 7)
        {
            return new Rect(0.7f, 0.4f, 0.2f, 0.2f);
        }
        else if (screenI == 8)
        {
            return new Rect(0.7f, 0.7f, 0.2f, 0.2f);
        }
        else
        {
            return new Rect();
        }
    }
}
