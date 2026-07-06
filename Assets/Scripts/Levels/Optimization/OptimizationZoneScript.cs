using System;
using System.Collections.Generic;
using System.Linq;
using FunkyCode;
using Kit.Camera;
using UnityEngine;

// This script deactivates all child game objects when the player leaves the area
// and reactivates them when the player enters the area, except for those specified in the `_exceptions` array.
[RequireComponent(typeof(Collider2D))]
public class OptimizationZoneScript : MonoBehaviour
{
    [SerializeField]
    private GameObject[] _exceptions;
    [SerializeField]
    private GameObject[] _gameObjectsWithLightColliders;

    private Collider2D _collider2D;
    private List<LightCollider2D> _lightColliders = new();
    private List<SpriteRenderer> _spriteRenderers = new();

    private bool _isPlayerInside;
    public bool IsPlayerInside => _isPlayerInside;

    private void Awake()
    {
        _collider2D = GetComponent<Collider2D>();

        foreach (GameObject gameObjectWithLightCollider in _gameObjectsWithLightColliders)
        {
            _lightColliders.AddRange(GetChildren(gameObjectWithLightCollider)
                .SelectMany(child => child.GetComponents<LightCollider2D>()));
            _spriteRenderers.AddRange(GetChildren(gameObjectWithLightCollider)
                .SelectMany(child => child.GetComponents<SpriteRenderer>()));
        }
    }

    private static List<GameObject> GetChildren(GameObject gameObject)
    {
        List<GameObject> children = new List<GameObject>();

        foreach (Transform child in gameObject.transform)
        {
            if (child is null) continue;

            children.Add(child.gameObject);

            children.AddRange(GetChildren(child.gameObject));
        }

        return children;
    }

    private GameObject _playerObject;

    private void Start()
    {
        // _playerObject = PlayerScript.Instance.gameObject;
        _playerObject = CameraScript.Main.gameObject;

        if (PlayerScript.Instance != null)
        {
            Vector2 playerPosition = PlayerScript.Instance.transform.position;

            if (_collider2D.bounds.Contains(playerPosition))
            {
                _isPlayerInside = true;
                return;
            }
        }

        foreach (Transform child in transform)
        {
            if (!_exceptions.Contains(child.gameObject))
            {
                child.gameObject.SetActive(false);
            }
        }

        foreach (LightCollider2D lightCollider in _lightColliders)
        {
            lightCollider.enabled = false;
        }

        foreach (SpriteRenderer spriteRenderer in _spriteRenderers)
        {
            spriteRenderer.enabled = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject == _playerObject)
        {
            _isPlayerInside = true;

            foreach (Transform child in transform)
            {
                if (!_exceptions.Contains(child.gameObject))
                {
                    child.gameObject.SetActive(true);
                }
            }

            foreach (LightCollider2D lightCollider in _lightColliders)
            {
                lightCollider.enabled = true;
            }

            foreach (SpriteRenderer spriteRenderer in _spriteRenderers)
            {
                spriteRenderer.enabled = true;
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject == _playerObject)
        {
            _isPlayerInside = false;

            foreach (Transform child in transform)
            {
                if (!_exceptions.Contains(child.gameObject))
                {
                    child.gameObject.SetActive(false);
                }
            }

            foreach (LightCollider2D lightCollider in _lightColliders)
            {
                lightCollider.enabled = false;
            }

            foreach (SpriteRenderer spriteRenderer in _spriteRenderers)
            {
                spriteRenderer.enabled = false;
            }
        }
    }
}
