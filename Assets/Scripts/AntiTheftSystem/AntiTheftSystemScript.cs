using Kit.Dialogue;
using UnityEngine;

public class AntiTheftSystemScript : MonoBehaviour
{
    [SerializeField]
    private DialogueStarter _putItBackDialogueStarter;

    private ILootable _lastUsedItemAdder;

    private void Awake()
    {
        DialogueSystem.OnPlayerResponseHasBeenChosenEvent += OnPlayerResponseHasBeenChosen;
        ItemAdderScript.OnLootableTakenEvent += OnLootableTaken;
        DoorKeyScript.OnLootableTakenEvent += OnLootableTaken;
        ArtifactAdderScript.OnLootableTakenEvent += OnLootableTaken;
    }

    private void OnDestroy()
    {
        DialogueSystem.OnPlayerResponseHasBeenChosenEvent -= OnPlayerResponseHasBeenChosen;
        ItemAdderScript.OnLootableTakenEvent -= OnLootableTaken;
        DoorKeyScript.OnLootableTakenEvent -= OnLootableTaken;
        ArtifactAdderScript.OnLootableTakenEvent -= OnLootableTaken;
    }

    private void OnPlayerResponseHasBeenChosen(PlayerResponse playerResponse)
    {
        if (playerResponse.PlayerResponseName == "put_it_back_player_ok_response")
        {
            _lastUsedItemAdder.ReverseBeingTaken();
        }
        else if (playerResponse.PlayerResponseName == "put_it_back_player_refuse_response")
        {
            if (_lastUsedItemAdder.OwnerBotScript == null)
            {
                Debug.LogError("OwnerBotScript is null!");
                return;
            }

            _lastUsedItemAdder.OwnerBotScript.PlayerRelationship.SetViewTowards(ViewTowards.AttackOnSight, ViewTowardsUpdateRule.ActiveOnly); // TODO: This must be failing!!!
        }
    }

    private void OnLootableTaken(ILootable lootable)
    {
        if (lootable.OwnerBotScript == null)
        {
            return;
        }

        _lastUsedItemAdder = lootable;

        PlayerRelationship playerHostile = lootable.OwnerBotScript.PlayerRelationship;

        if (playerHostile.GetViewTowards() == ViewTowards.AttackOnSight)
        {
            return;
        }

        if (playerHostile.Visibility is Visibility.True or Visibility.AbsoluteTrue or Visibility.BorderTrue)
        {
            _putItBackDialogueStarter.Execute(lootable.OwnerBotScript.DialogueableNpcScript);
        }
    }
}
