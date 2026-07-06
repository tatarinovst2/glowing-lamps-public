using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class ShotScript : MonoBehaviour, IHavingAttacker
{
    [SerializeField]
    private bool _destroyOnCollision = true;
    [SerializeField]
    private int _allowRicochets = 1;
    [SerializeField]
    private bool _destroyOnTime = true;
    [SerializeField]
    private float _destroyAfterSeconds = 1f;
    [SerializeField]
    private bool _destroyWhenStationary = true;
    [SerializeField]
    private GameObject _shotSoundPrefab;

    private float _speed;
    private Vector3 _lastPosition = Vector3.zero;

    private HumanoidScript _attackerScript;
    public HumanoidScript AttackerScript => _attackerScript;

    public void SetAttackerScript(HumanoidScript attackerScript)
    {
        _attackerScript = attackerScript;
    }

    public void SetDestroyAfterSeconds(float seconds)
    {
        _destroyAfterSeconds = seconds;
    }

    private Rigidbody2D _rigidBody;
    private Collider2D _collider;
    public Collider2D Collider => _collider;

    private int _collisions;

    protected virtual void OnCollision(Collision2D collision)
    {
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        _collisions += 1;

        if (collision.gameObject.layer == LayerMask.NameToLayer("Walls"))
        {
            Vector2 normal = collision.GetContact(0).normal;
            Vector2 vel = _rigidBody.velocity;

            if (Vector2.Angle(vel, normal) > 60f && _collisions < _allowRicochets)
            {
                return;
            }
        }
        else if (collision.gameObject.layer == LayerMask.NameToLayer("CCTV"))
        {
            ClosedCurcuitCameraScript closedCurcuitCameraScript = collision.gameObject.GetComponent<ClosedCurcuitCameraScript>();

            closedCurcuitCameraScript.Break();
        }

        OnCollision(collision);

        if (_destroyOnCollision)
        {
            Destroy(gameObject);
        }
    }

    private void Awake()
    {
        _rigidBody = GetComponent<Rigidbody2D>();
        _collider = GetComponent<Collider2D>();
    }

    private void Start()
    {
        if (_shotSoundPrefab != null)
        {
            Instantiate(_shotSoundPrefab, transform.position, Quaternion.identity);
        }
    }

    private void Update()
    {
        _speed = (transform.position - _lastPosition).magnitude;
        _lastPosition = transform.position;

        if (_destroyWhenStationary && _speed < 0.05f && _speed != 0f)
        {
            Destroy(gameObject);
        }

        _destroyAfterSeconds -= Time.deltaTime;

        if (_destroyOnTime && _destroyAfterSeconds < 0f)
        {
            Destroy(gameObject);
        }

        UsefulFunctions.UpdateCollisionsForProjectile(gameObject, _attackerScript);
    }
}
