using System;
using Kit.Controls;
using Kit.Interaction;
using Kit.Messages;
using Kit.Weapons;
using UnityEngine;

public class PlaceableWeaponScript : WeaponScript
{
    [SerializeField]
    private GameObject _objectToPlacePrefab;
    [SerializeField]
    private GameObject _objectToPlacePresenter;
    private PlaceableScript _placeableScript;

    [SerializeField]
    private Binder _binder;
    [SerializeField]
    private BinderTrigger _binderTrigger;

    [SerializeField]
    private LayerMask _groundLayerMask;
    protected LayerMask GroundLayerMask => _groundLayerMask;

    private Bind _bind;

    private Vector2 _currentSpawnPosition;
    protected Vector2 CurrentSpawnPosition => _currentSpawnPosition;
    private bool _canPlace;
    protected bool CanPlace => _canPlace;

    public delegate void OnPlaceableWeaponSpawned(PlaceableWeaponScript placeableWeaponScript, GameObject spawnedObject);
    public static event OnPlaceableWeaponSpawned OnPlaceableWeaponSpawnedEvent;

    protected void Start()
    {
        _bind = ControlsScript.InGameControls.BindWithName(_binder.BindName);

        if (_objectToPlacePrefab.TryGetComponent<PlaceableScript>(out _) == false)
        {
            Debug.LogError($"Placeable weapon {Weapon.WeaponName} must have a PlaceableScript component on the object to place.");
        }

        _placeableScript = _objectToPlacePrefab.GetComponent<PlaceableScript>();
    }

    public override void OnSetCurrent(bool isCurrentWeapon)
    {
        base.OnSetCurrent(isCurrentWeapon);

        _objectToPlacePresenter.SetActive(isCurrentWeapon);
    }

    protected virtual void UpdateSpawnPosition()
    {
        Vector2 spawnPosition = PlayerScript.Instance.Position();

        if (PlayerScript.Instance.IsFlipped == false)
        {
            spawnPosition.x += 0.3f;
        }
        else
        {
            spawnPosition.x -= 0.3f;
        }

        RaycastHit2D hit = Physics2D.Raycast(spawnPosition, Vector2.down, 1f, _groundLayerMask);

        if (hit.collider != null)
        {
            spawnPosition.y = hit.point.y + _placeableScript.HalfHeight;
            _canPlace = true;
        }
        else
        {
            spawnPosition.y = PlayerScript.Instance.Position().y - 0.3f;
            _canPlace = false;
        }

        _currentSpawnPosition = new Vector3(spawnPosition.x, spawnPosition.y, _objectToPlacePrefab.transform.position.z);

        RaycastHit2D hitWall = Physics2D.Linecast(
            PlayerScript.Instance.Position(), _currentSpawnPosition + new Vector2(0f, 0.05f), InteractionSystem.Instance.InteractionBlockLayerMask);

        if (hitWall.collider != null)
        {
            _canPlace = false;
        }
    }

    protected virtual GameObject SpawnObject()
    {
        GameObject placedObject = Instantiate(_objectToPlacePrefab);

        placedObject.transform.position = _currentSpawnPosition;

        if (placedObject.TryGetComponent<InstantiateableObjectScript>(out InstantiateableObjectScript instantiateableObjectScript))
        {
            instantiateableObjectScript.Configure(InstantiateableSystem.GenerateNewPlaceableTag());
        }

        OnPlaceableWeaponSpawnedEvent?.Invoke(this, placedObject);

        return placedObject;
    }

    protected virtual void UpdateSpawn()
    {
        if (_bind.IsTriggered(_binderTrigger))
        {
            if (_canPlace)
            {
                SpawnObject();
                WeaponsSystem.Instance.TryRemoveWeapon(Weapon);
            }
            else
            {
                MessageSystem.Instance.ShowMessage(MessageSystem.Instance.GetMessage("can_not_put_here"));
            }
        }
    }

    protected virtual void UpdatePresenter()
    {
        if (WeaponsSystem.Instance.CurrentWeapon != Weapon)
        {
            _objectToPlacePresenter.SetActive(false);
            return;
        }

        _objectToPlacePresenter.transform.position = _currentSpawnPosition;

        if (_canPlace)
        {
            _objectToPlacePresenter.GetComponent<SpriteRenderer>().color = Color.white;
        }
        else
        {
            _objectToPlacePresenter.GetComponent<SpriteRenderer>().color = Color.red;
        }
    }

    public override void CurrentWeaponUpdate()
    {
        base.CurrentWeaponUpdate();

        UpdateSpawnPosition();
        UpdateSpawn();
    }

    private void LateUpdate()
    {
        UpdatePresenter();
    }
}
