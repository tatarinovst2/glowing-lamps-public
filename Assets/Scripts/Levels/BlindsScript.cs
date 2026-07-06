using System.Collections.Generic;
using UnityEngine;

public class BlindsScript : MonoBehaviour
{
    private Animator _animator;

    private List<HumanoidScript> _humanoidsAround = new();

    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Player") ||
            other.gameObject.layer == LayerMask.NameToLayer("Characters"))
        {
            if (other.TryGetComponent<HumanoidScript>(out var humanoidScript))
            {
                _humanoidsAround.Add(humanoidScript);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Player") ||
            other.gameObject.layer == LayerMask.NameToLayer("Characters"))
        {
            if (other.TryGetComponent<HumanoidScript>(out var humanoidScript))
            {
                if (_humanoidsAround.Contains(humanoidScript))
                {
                    _humanoidsAround.Remove(humanoidScript);
                }
            }
        }
    }

    private void Update()
    {
        if (_humanoidsAround.Count > 0)
        {
            bool isAnyHumanoidMoving = false;

            foreach (HumanoidScript humanoidScript in _humanoidsAround)
            {
                if (humanoidScript.RigidBody.velocity.magnitude > 0.1f)
                {
                    isAnyHumanoidMoving = true;
                    break;
                }
            }

            if (isAnyHumanoidMoving)
            {
                _animator.Play("Jiggle");
            }
            else
            {
                _animator.Play("Idle");
            }
        }
        else
        {
            _animator.Play("Idle");
        }
    }
}
