using Kit.Interaction;
using Kit.Items;
using Kit.Messages;
using Kit.Sounds;
using UnityEngine;
using Random = UnityEngine.Random;
using TextData = Kit.Localization.TextData;

public class VendingMachineScript : MonoBehaviour, IEasilyInteractable
{
    [SerializeField]
    private Item _itemToUse;
    [SerializeField]
    private int _itemToUseAmount = 1;
    [SerializeField]
    private GameObject _objectToSpawn;
    [SerializeField]
    private AudioSource _spawningAudioSource;
    [SerializeField]
    private Transform _lowerLeftSpawnPoint;
    [SerializeField]
    private Transform _upperRightSpawnPoint;

    private RandomSoundScript _randomSoundScript;

    private void Awake()
    {
        if (_spawningAudioSource != null)
        {
            if (_spawningAudioSource.GetComponent<RandomSoundScript>() != null)
            {
                _randomSoundScript = _spawningAudioSource.GetComponent<RandomSoundScript>();
            }
        }
    }

    public void Action(InteractorScript interactorScript, KeyEasilyInteractableScript keyEasilyInteractableScript)
    {
        ItemCell itemCell = ItemSystem.Instance.ReturnItemCellWithName(_itemToUse.Name);

        if (itemCell == null)
        {
            Debug.LogError("No itemCell found for using itemName: " + _itemToUse.Name);
            return;
        }

        if (itemCell.CurrentAmount < _itemToUseAmount)
        {
            TextData messageTextData = new TextData(new []
            {
                MessageSystem.Instance.GetMessage("not_enough_item").TextData,
                _itemToUse.TextData
            });

            MessageSystem.Instance.ShowMessage(messageTextData, new TextData(_itemToUseAmount.ToString()));
            return;
        }

        ItemSystem.Instance.TryUseItem(_itemToUse, _itemToUseAmount);
        SpawnObject();
    }

    public void OnInteractableAreaLeave()
    {
        
    }

    public void OnInteractableAreaEnter()
    {
        
    }

    private void SpawnObject()
    {
        Vector3 spawnPosition = new Vector3(
            Random.Range(_lowerLeftSpawnPoint.position.x, _upperRightSpawnPoint.position.x),
            Random.Range(_lowerLeftSpawnPoint.position.y, _upperRightSpawnPoint.position.y),
            _lowerLeftSpawnPoint.position.z);

        Instantiate(_objectToSpawn, spawnPosition, Quaternion.identity);

        if (_spawningAudioSource != null)
        {
            if (_randomSoundScript != null)
            {
                _randomSoundScript.PlayRandomSound();
            }
            else
            {
                _spawningAudioSource.Play();
            }
        }
    }
}
