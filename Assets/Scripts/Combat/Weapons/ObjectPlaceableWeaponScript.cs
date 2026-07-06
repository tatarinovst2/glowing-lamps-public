using Kit.Controls;
using Kit.Interaction;
using Kit.Messages;
using Kit.Weapons;
using UnityEngine;

public class ObjectPlaceableWeaponScript : WeaponScript
{
    [SerializeField]
    private GameObject _objectToPlacePresenter;
    protected GameObject ObjectToPlacePresenter => _objectToPlacePresenter;

    [SerializeField]
    private Binder _binder;
    [SerializeField]
    private BinderTrigger _binderTrigger;

    [SerializeField]
    private LayerMask _groundLayerMask;
    [SerializeField]
    private float _spawnDistance = 0.3f;
    protected float SpawnDistance => _spawnDistance;

    private Bind _bind;

    private Vector3 _currentSpawnPosition;
    private bool _canPlace;

    protected void SetCurrentSpawnPosition(Vector3 position)
    {
        _currentSpawnPosition = position;
    }

    protected void SetCanPlace(bool canPlace)
    {
        _canPlace = canPlace;
    }

    protected void Start()
    {
        _bind = ControlsScript.InGameControls.BindWithName(_binder.BindName);
    }

    public override void OnSetCurrent(bool isCurrentWeapon)
    {
        base.OnSetCurrent(isCurrentWeapon);

        if (ObjectAdderScript.Current != null) // Drop the previous one
        {
            ObjectAdderScript.Current.DropObject(); // Should be dropped before _currentObject Script is overwritten

            if (isCurrentWeapon == false)
            {
                WeaponsSystem.Instance.TryRemoveWeapon(Weapon);
            }
        }
    }

    protected virtual void UpdateSpawnPosition()
    {
        if (ObjectAdderScript.Current == null)
        {
            Debug.LogError("ObjectAdderScript.Current is null, cannot update spawn position.");
            return;
        }

        Vector2 spawnPosition = PlayerScript.Instance.Position();

        if (PlayerScript.Instance.IsFlipped == false)
        {
            spawnPosition.x += _spawnDistance;
        }
        else
        {
            spawnPosition.x -= _spawnDistance;
        }

        (Vector3 position, bool canPlace) = GetSpawnPosition(spawnPosition);
        SetCurrentSpawnPosition(new Vector3(position.x, position.y, position.z));// ObjectAdderScript.Current.transform.position.z));
        SetCanPlace(canPlace);
    }

    protected (Vector3, bool) GetSpawnPosition(Vector2 initialPosition, bool checkWidth = true)
    {
        PlaceableScript placeableScript = ObjectAdderScript.Current.GetComponent<PlaceableScript>();

        Vector3 spawnPosition = initialPosition;

        // Check ground

        RaycastHit2D hit = Physics2D.Raycast(initialPosition, Vector2.down, 1f, 
            _groundLayerMask);

        if (hit.collider != null)
        {
            spawnPosition.y = hit.point.y + placeableScript.HalfHeight;
            spawnPosition.z = hit.collider.gameObject.transform.position.z;
        }
        else
        {
            spawnPosition.y = PlayerScript.Instance.Position().y - 0.3f;
            return (spawnPosition, false);
        }

        // Check if spawn position is blocked

        RaycastHit2D hitWall = Physics2D.Linecast(
            PlayerScript.Instance.Position(), (Vector2)_currentSpawnPosition + new Vector2(0f, 0.05f), 
            InteractionSystem.Instance.InteractionBlockLayerMask);

        if (hitWall.collider != null)
        {
            return (spawnPosition, false);
        }

        // Check width

        if (checkWidth == false)
        {
            return (spawnPosition, true);
        }

        Vector2 leftCheck = new Vector2(spawnPosition.x - placeableScript.HalfWidth, spawnPosition.y);
        Vector2 rightCheck = new Vector2(spawnPosition.x + placeableScript.HalfWidth, spawnPosition.y);

        RaycastHit2D hitLeft = Physics2D.Linecast(leftCheck, rightCheck,
            InteractionSystem.Instance.InteractionBlockLayerMask);

        if (hitLeft.collider != null)
        {
            return (spawnPosition, false);
        }

        //

        return (spawnPosition, true);
    }

    protected virtual GameObject SpawnObject()
    {
        if (ObjectAdderScript.Current == null)
        {
            Debug.LogError("ObjectAdderScript.Current is null, cannot spawn object.");
            return null;
        }

        GameObject objectToPlace = ObjectAdderScript.Current.gameObject;
        ObjectAdderScript.ForgetAboutObject();

        objectToPlace.gameObject.SetActive(true);
        objectToPlace.transform.localRotation = Quaternion.Euler(0, 0, 0);
        objectToPlace.transform.position = _currentSpawnPosition;

        return objectToPlace;
    }

    protected virtual void UpdateSpawn()
    {
        if (_bind == null)
        {
            _bind = ControlsScript.InGameControls.BindWithName(_binder.BindName);

            if (_bind == null)
            {
                Debug.LogError("Bind is null, cannot update spawn for: " + Weapon.name);
                return;
            }
        }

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
            _objectToPlacePresenter.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.7f);
        }
        else
        {
            _objectToPlacePresenter.GetComponent<SpriteRenderer>().color = new Color(1f, 0f, 0f, 0.7f);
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
