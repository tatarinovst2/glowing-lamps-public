using Kit.Interaction;
using UnityEngine;

public class PlayerTeleportTriggeredScript : MonoBehaviour
{
    [SerializeField]
    private TeleporterScript _teleporterScript;
    [SerializeField]
    private Vector2 _connectedTeleportPosition;

    private ITriggering _triggering;
    private void Start()
    {
        _triggering = GetComponent<ITriggering>();

        if (_triggering == null)
        {
            Debug.LogError("PlayerDialogueableTriggeredScript: No ITriggering found on GameObject.");
            return;
        }

        _triggering.OnTriggerFireEvent += OnTriggerFired;
    }

    private void OnDestroy()
    {
        if (_triggering == null)
        {
            return;
        }

        _triggering.OnTriggerFireEvent -= OnTriggerFired;
    }

    private void OnTriggerFired(ITriggering triggering, GameObject initiatorObject)
    {
        if (_teleporterScript != null)
        {
            _teleporterScript.Teleport();
        }
        else
        {
            PlayerScript.Instance.Teleport(_connectedTeleportPosition);
        }
    }
}
