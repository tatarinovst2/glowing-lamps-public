using UnityEngine;

public class DoorBlockerObjectPlaceableWeaponScript : ObjectPlaceableWeaponScript
{
    private TeleporterScript _possibleTeleporterScript;
    private DoorScript _possibleDoorScript;

    private float _doorDistanceToPlace = 0.4333333f;
    private Vector2 _spawnPosition;

    protected override void UpdateSpawnPosition()
    {
        Vector2 playerPosition = PlayerScript.Instance.Position();

        if (PlayerScript.Instance.IsFlipped == false)
        {
            _spawnPosition = playerPosition + new Vector2(SpawnDistance, 0f);
        }
        else
        {
            _spawnPosition = playerPosition - new Vector2(SpawnDistance, 0f);
        }

        _possibleTeleporterScript = DoorBlockerScript.GetPossibleTeleporterFor(_spawnPosition);
        _possibleDoorScript = DoorBlockerScript.GetPossibleDoorFor(_spawnPosition);

        // Get rid of farthest

        if (_possibleTeleporterScript != null && _possibleDoorScript != null)
        {
            float distanceToTeleporter = Vector2.Distance(_possibleTeleporterScript.transform.position, _spawnPosition);
            float distanceToDoor = Vector2.Distance(_possibleDoorScript.transform.position, _spawnPosition);

            if (distanceToTeleporter < distanceToDoor)
            {
                _possibleDoorScript = null;
            }
            else
            {
                _possibleTeleporterScript = null;
            }
        }

        // Actions

        if (_possibleTeleporterScript != null)
        {
            (Vector3 position, bool _) = GetSpawnPosition(_possibleTeleporterScript.transform.position);
            position.z = _possibleTeleporterScript.transform.position.z - 0.1f;

            SetCurrentSpawnPosition(position);
            SetCanPlace(true); // Can always place if there is a free slot
            return;
        }

        if (_possibleDoorScript != null)
        {
            if (playerPosition.x < _possibleDoorScript.transform.position.x)
            {
                _spawnPosition = (Vector2)_possibleDoorScript.transform.position - new Vector2(_doorDistanceToPlace, 0f);
            }
            else
            {
                _spawnPosition = (Vector2)_possibleDoorScript.transform.position + new Vector2(_doorDistanceToPlace, 0f);
            }

            (Vector3 position, bool canPlace) = GetSpawnPosition(_spawnPosition, checkWidth: false);

            if (position.x < _possibleDoorScript.transform.position.x)
            {
                position.z = _possibleDoorScript.transform.position.z - 0.1f;
            }
            else
            {
                position.z = _possibleDoorScript.transform.position.z + 0.1f;
            }

            SetCurrentSpawnPosition(position);
            SetCanPlace(canPlace);
            return;
        }

        base.UpdateSpawnPosition();
    }

    protected override GameObject SpawnObject()
    {
        GameObject doorBlocker = base.SpawnObject();

        if (doorBlocker.TryGetComponent<DoorBlockerScript>(out DoorBlockerScript doorBlockerScript) == false)
        {
            Debug.LogError($"Chair object {doorBlocker.name} must have a ChairScript component to block the teleporter.");
            return doorBlocker;
        }

        if (_possibleDoorScript != null)
        {
            doorBlockerScript.BlockDoor(_possibleDoorScript);
        }

        if (_possibleTeleporterScript != null)
        {
            doorBlockerScript.BlockTeleporter(_possibleTeleporterScript);
        }

        return doorBlocker;
    }

    protected override void UpdatePresenter()
    {
        DoorBlockerScript possibleDoorBlockerScript = ObjectAdderScript.Current?.GetComponent<DoorBlockerScript>();

        if (possibleDoorBlockerScript == null)
        {
            Debug.LogError("ObjectAdderScript.Current is null or does not have a ChairScript component.");
            base.UpdatePresenter();
            return;
        }

        if (_possibleTeleporterScript == null && _possibleDoorScript == null)
        {
            ObjectToPlacePresenter.GetComponent<SpriteRenderer>().sprite = possibleDoorBlockerScript.DefaultSprite;
        }
        else if (_possibleTeleporterScript != null)
        {
            ObjectToPlacePresenter.GetComponent<SpriteRenderer>().sprite = possibleDoorBlockerScript.BlockingTeleporterSprite;
        }
        else if (_possibleDoorScript != null)
        {
            if (_spawnPosition.x < _possibleDoorScript.transform.position.x)
            {
                ObjectToPlacePresenter.GetComponent<SpriteRenderer>().sprite = possibleDoorBlockerScript.BlockingDoorFromLeftSprite;
            }
            else
            {
                ObjectToPlacePresenter.GetComponent<SpriteRenderer>().sprite = possibleDoorBlockerScript.BlockingDoorFromRightSprite;
            }
        }

        base.UpdatePresenter();
    }
}
