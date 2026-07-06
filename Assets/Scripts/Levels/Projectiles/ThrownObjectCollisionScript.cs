using System;
using UnityEngine;

public class ThrownObjectCollisionScript : MonoBehaviour
{
    [SerializeField] 
    private float _timeToIgnoreStairsCollision = 1f;
    
    private bool _flyingUpwards;
    
    private Rigidbody2D _rigidBody;
    private Collider2D _collider;
    public Collider2D Collider => _collider;

    private float _timeSinceLoad;

    private bool _hasCollided;

    private void Awake()
    {
        _rigidBody = GetComponent<Rigidbody2D>();
        _collider = GetComponent<Collider2D>();
    }

    private void Start()
    {
        _flyingUpwards = _rigidBody.velocity.y > 0.01f;
    }

    private void Update()
    {
        _timeSinceLoad += Time.deltaTime;
        _flyingUpwards = _rigidBody.velocity.y > 0.01f;
        
        UpdateCollision();
    }

    private void OnCollisionExit2D(Collision2D col)
    {
        _hasCollided = true;
    }

    private void UpdateCollision()
    {
        if ((_flyingUpwards || 
            _timeSinceLoad < _timeToIgnoreStairsCollision) &&
            _hasCollided == false)
        {
            FloorObjectScript.SetIgnoreCollisionForThrownObjects(this, true);

            foreach (LadderScript ladderScript in MainScript.Instance.LadderScripts)
            {
                Physics2D.IgnoreCollision(ladderScript.Collider, _collider, true);
            }
        }
        else
        {
            FloorObjectScript.SetIgnoreCollisionForThrownObjects(this, false);
            
            foreach (LadderScript ladderScript in MainScript.Instance.LadderScripts)
            {
                Physics2D.IgnoreCollision(ladderScript.Collider, _collider, false);
            }
        }
    }
}