using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

[RequireComponent(typeof(Collider2D))]
public class FloorObjectScript : MonoBehaviour
{
    [SerializeField] 
    private bool _ignoreCollisionForHumanoids = true;
    public bool IgnoreCollisionForHumanoids => _ignoreCollisionForThrownObjects;

    [FormerlySerializedAs("_ignoreCollisionForProjectiles")]
    [SerializeField]
    private bool _ignoreCollisionForThrownObjects = true;
    public bool IgnoreCollisionForProjectiles => _ignoreCollisionForHumanoids;

    [SerializeField]
    private bool _ignoreCollisionForHumanoidsBelow;

    private static List<FloorObjectScript> _forHumanoids = new();
    private static List<FloorObjectScript> _forThrownObjects = new();

    private static Dictionary<HumanoidScript, bool> _humanoidCollisionIgnoreState = new();

    private Collider2D _collider;
    public Collider2D Collider => _collider;

    private void Awake()
    {
        _collider = GetComponent<Collider2D>();
    }

    private void OnEnable()
    {
        if (_ignoreCollisionForHumanoids)
        {
            _forHumanoids.Add(this);
        }

        if (_ignoreCollisionForThrownObjects)
        {
            _forThrownObjects.Add(this);
        }

        UpdateCollisionForHumanoids();
    }

    private void OnDisable()
    {
        if (_ignoreCollisionForHumanoids)
        {
            _forHumanoids.Remove(this);
        }

        if (_ignoreCollisionForThrownObjects)
        {
            _forThrownObjects.Remove(this);
        }
    }

    public static void SetIgnoreCollisionForHumanoids(HumanoidScript humanoidScript, bool ignoreCollision)
    {
        _humanoidCollisionIgnoreState[humanoidScript] = ignoreCollision;

        foreach (FloorObjectScript floorObjectScript in _forHumanoids)
        {
            floorObjectScript.UpdateCollisionForHumanoid(humanoidScript);
        }
    }

    public void UpdateCollisionForHumanoid(HumanoidScript humanoidScript)
    {
        bool ignoreCollision = _humanoidCollisionIgnoreState.ContainsKey(humanoidScript) && _humanoidCollisionIgnoreState[humanoidScript];

        if (ignoreCollision == false && _ignoreCollisionForHumanoidsBelow)
        {
            if (humanoidScript.Position().y - humanoidScript.StartingHalfHeight + 0.1f < transform.position.y)
            {
                Physics2D.IgnoreCollision(humanoidScript.Collider, Collider, true);
                return;
            }
        }

        Physics2D.IgnoreCollision(humanoidScript.Collider, Collider, ignoreCollision);
    }

    public void UpdateCollisionForHumanoids()
    {
        foreach (HumanoidScript humanoidScript in HumanoidScript.ActiveHumanoidScripts)
        {
            UpdateCollisionForHumanoid(humanoidScript);
        }
    }

    public static void SetIgnoreCollisionForThrownObjects(ThrownObjectCollisionScript thrownObjectCollisionScript, bool ignoreCollision)
    {
        foreach (FloorObjectScript floorObjectScript in _forThrownObjects)
        {
            Physics2D.IgnoreCollision(thrownObjectCollisionScript.Collider, floorObjectScript.Collider, ignoreCollision);
        }
    }
}
