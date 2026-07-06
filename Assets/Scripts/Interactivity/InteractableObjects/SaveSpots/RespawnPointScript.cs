using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Kit.UI;
using Kit.Interaction;
using Kit.Saving;

public class RespawnPointScript : GLKeyInteractableObjectScript, IStashable, ITagConfigureable
{
    [Header("Respawn point")]
    [SerializeField]
    private int _respawnPointTag;
    public int RespawnPointTag => _respawnPointTag;

    [Header("Optional")]
    [SerializeField]
    private Transform _spawnTransform;

    public bool IsTaken => false;
    public GameObject GameObject => gameObject;

    public void Activate()
    {
        enabled = true;
    }

    public void Deactivate()
    {
        enabled = false;
    }

    public void SetAsCurrent()
    {
        RespawnPointSystem.Instance.SetAsCurrent(this);
    }

    public void Configure(int respawnPointTag)
    {
        _respawnPointTag = respawnPointTag;
    }

    public Vector2 SpawnPosition
    {
        get
        {
            if (_spawnTransform == null)
            {
                int layerMask = LayerMask.GetMask("Ground", "Walls", "Stairs");

                RaycastHit2D raycastHit = Physics2D.Raycast(transform.position, Vector2.down, 2f, layerMask);

                float playerHeight = 0.666667f;

                if (raycastHit)
                {
                    return raycastHit.point + new Vector2(0f, playerHeight);
                }
                else
                {
                    Debug.LogError("Respawn point – have found no ground!");
                    return (Vector2)transform.position;
                }
            }
            else
            {
                return _spawnTransform.transform.position;
            }
        }
    }

    public override bool IsInteractivityBlocked()
    {
        if (PlayerScript.Instance.PlayerActionState == PlayerActionState.ActiveCombat ||
            PlayerScript.Instance.PlayerPositionState == PlayerPositionState.InVentilation)
        {
            return true;
        }

        return base.IsInteractivityBlocked();
    }

    protected override void Action(InteractorScript interactorScript)
    {
        base.Action(interactorScript);

        SetAsCurrent();
        MainScript.Instance.TriggerAutoSave(false);
    }
}
