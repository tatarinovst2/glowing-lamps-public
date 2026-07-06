using System;
using Kit.Camera;
using Kit.Effects;
using UnityEngine;

public class VentilationPortalScript : MonoBehaviour
{
    [SerializeField]
    private VentilationScript _targetVentilationScript;
    [SerializeField]
    private float _distanceAtWhichToAppear = 2f;

    private BoxCollider2D _boxCollider2D;

    private void Awake()
    {
        _boxCollider2D = GetComponent<BoxCollider2D>();
    }

    public bool IsPlayerInside()
    {
        Vector2 playerPosition = PlayerScript.Instance.Position();

        if (_boxCollider2D.OverlapPoint(playerPosition))
        {
            return true;
        }

        return false;
    }

    public void TeleportPlayer()
    {
        if (_targetVentilationScript == null)
        {
            Debug.LogError("VentilationPortalScript - TeleportPlayer() - no target ventilation script assigned.");
            return;
        }

        Vector3 targetPosition = _targetVentilationScript.transform.position;
        Vector3 playerPosition = PlayerScript.Instance.transform.position;

        Vector3 direction = (targetPosition - playerPosition).normalized;
        Vector3 newPosition = targetPosition - direction * _distanceAtWhichToAppear;

        PlayerScript.Instance.SetPosition(newPosition);
        CameraScript.Main.ForceSetCameraPosition(newPosition + new Vector3(0f, 1f));
        EffectsScript.Instance.BlackScreenTransition.Play();
    }
}
