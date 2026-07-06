using System;
using Kit.Controls;
using Kit.Interaction;
using Kit.Messages;
using Kit.Saving;
using Kit.Weapons;
using UnityEngine;

public class ExplosiveWeaponScript : WeaponScript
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

    private Bind _bind;

    private Vector3 _currentSpawnPosition;
    private bool _canPlace;

    private bool _chargePlaced;
    private GameObject _placedObject;
    public GameObject PlacedObject => _placedObject;

    protected void Start()
    {
        _bind = ControlsScript.InGameControls.BindWithName(_binder.BindName);

        if (_objectToPlacePrefab.TryGetComponent<ExplosionScript>(out _) == false)
        {
            Debug.LogError($"Explosive weapon {Weapon.WeaponName} must have an ExplosionScript component on the object to place.");
        }

        if (_objectToPlacePrefab.TryGetComponent<PlaceableScript>(out _) == false)
        {
            Debug.LogError($"Placeable weapon {Weapon.WeaponName} must have a PlaceableScript component on the object to place.");
        }

        _placeableScript = _objectToPlacePrefab.GetComponent<PlaceableScript>();

        ExplosionScript.OnExplodeEvent += OnExplode;
    }

    private void OnDestroy()
    {
        ExplosionScript.OnExplodeEvent -= OnExplode;
    }

    private void OnExplode(ExplosionScript explosionScript) // This is for cases when the explosive is detonated by another explosive
    {
        if (explosionScript.gameObject == _placedObject)
        {
            _chargePlaced = false;
            WeaponsSystem.Instance.TryRemoveWeapon(Weapon);
        }
    }

    private void UpdateSpawnPosition()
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
            PlayerScript.Instance.Position(), _currentSpawnPosition + new Vector3(0f, 0.05f), InteractionSystem.Instance.InteractionBlockLayerMask);

        if (hitWall.collider != null)
        {
            _canPlace = false;
        }
    }

    protected virtual void SpawnObject()
    {
        _chargePlaced = true;
        _placedObject = Instantiate(_objectToPlacePrefab);
        _placedObject.transform.position = _currentSpawnPosition;

        _bind.ResetValue();
    }

    public void ReturnExplosive()
    {
        _chargePlaced = false;
        Destroy(_placedObject);
    }

    protected virtual void UpdateSpawn()
    {
        if (_chargePlaced)
        {
            return;
        }

        if (_bind.IsTriggered(_binderTrigger))
        {
            if (_canPlace)
            {
                SpawnObject();
            }
            else
            {
                MessageSystem.Instance.ShowMessage(MessageSystem.Instance.GetMessage("can_not_put_here"));
            }
        }
    }

    protected virtual void UpdateExplode()
    {
        if (_chargePlaced == false)
        {
            return;
        }

        if (_bind.IsTriggered(_binderTrigger)) // Removal is done by the explosion script and the OnExplode event
        {
            _chargePlaced = false;
            _placedObject.GetComponent<ExplosionScript>().Explode();
            Destroy(_placedObject);
        }
    }

    private void UpdatePresenter()
    {
        if (WeaponsSystem.Instance.CurrentWeapon != Weapon)
        {
            _objectToPlacePresenter.SetActive(false);
            return;
        }
        
        if (_chargePlaced)
        {
            _objectToPlacePresenter.SetActive(false);
            return;
        }

        _objectToPlacePresenter.SetActive(true);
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
        UpdateExplode();
    }

    private void LateUpdate()
    {
        UpdatePresenter();
    }

    public override void Save()
    {
        base.Save();

        SaveSystem.SavePrefs.SetBool(Weapon.WeaponName + "ChargePlaced", _chargePlaced);

        if (_chargePlaced)
        {
            SaveSystem.SavePrefs.SetFloat(Weapon.WeaponName + "PlacedObjectX", _placedObject.transform.position.x);
            SaveSystem.SavePrefs.SetFloat(Weapon.WeaponName + "PlacedObjectY", _placedObject.transform.position.y);
        }
    }

    public override void Load()
    {
        base.Load();

        _chargePlaced = SaveSystem.SavePrefs.GetBool(Weapon.WeaponName + "ChargePlaced");

        if (_chargePlaced)
        {
            _placedObject = Instantiate(_objectToPlacePrefab);
            _placedObject.transform.position = new Vector3(
                SaveSystem.SavePrefs.GetFloat(Weapon.WeaponName + "PlacedObjectX"),
                SaveSystem.SavePrefs.GetFloat(Weapon.WeaponName + "PlacedObjectY"),
                _objectToPlacePrefab.transform.position.z);
        }
    }
}
