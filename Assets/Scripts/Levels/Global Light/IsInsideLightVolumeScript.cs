using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class IsInsideLightVolumeScript : MonoBehaviour
{
    public static readonly List<IsInsideLightVolumeScript> Active = new();
    
    private BoxCollider2D _boxCollider;

    private void Awake()
    {
        _boxCollider = GetComponent<BoxCollider2D>();
    }

    private void OnEnable()
    {
        Active.Add(this);
    }
    
    private void OnDisable()
    {
        Active.Remove(this);
    }
    
    public IsInsideLight IsInsideLightVolume(HumanoidScript humanoidScript)
    {
        Vector2 humanoidScriptPosition = humanoidScript.transform.position;
        Vector2 boxColliderPosition = _boxCollider.transform.position;
        Vector2 boxColliderSize = _boxCollider.size;
        
        if (humanoidScriptPosition.x > boxColliderPosition.x - boxColliderSize.x / 2 + 1f &&
            humanoidScriptPosition.x < boxColliderPosition.x + boxColliderSize.x / 2 - 1f &&
            humanoidScriptPosition.y > boxColliderPosition.y - boxColliderSize.y / 2 + 1f &&
            humanoidScriptPosition.y < boxColliderPosition.y + boxColliderSize.y / 2 - 1f)
        {
            return IsInsideLight.Yes;
        }
        
        if (humanoidScriptPosition.x > boxColliderPosition.x - boxColliderSize.x / 2 &&
                 humanoidScriptPosition.x < boxColliderPosition.x + boxColliderSize.x / 2 &&
                 humanoidScriptPosition.y > boxColliderPosition.y - boxColliderSize.y / 2 &&
                 humanoidScriptPosition.y < boxColliderPosition.y + boxColliderSize.y / 2)
        {
            return IsInsideLight.Close;
        }

        return IsInsideLight.No;
    }
}
