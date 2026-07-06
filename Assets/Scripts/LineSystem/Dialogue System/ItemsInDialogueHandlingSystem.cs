using System;
using Kit.Dialogue;
using Kit.Items;
using UnityEngine;

public class ItemsInDialogueHandlingSystem : MonoBehaviour
{
    private static ItemsInDialogueHandlingSystem _instance;
    public static ItemsInDialogueHandlingSystem Instance => _instance;

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        DialogueSystem.OnPlayerResponseHasBeenChosenEvent += PlayerResponseHasBeenHasBeenChosen;
    }

    private void OnDestroy()
    {
        DialogueSystem.OnPlayerResponseHasBeenChosenEvent -= PlayerResponseHasBeenHasBeenChosen;
    }

    private void PlayerResponseHasBeenHasBeenChosen(PlayerResponse playerResponse)
    {
        foreach (LockByItem lockByItem in playerResponse.LocksByItems)
        {
            if (lockByItem.UseOnChoice)
            {
                int amount = lockByItem.AmountToUseOnChoice;

                if (amount == 0)
                {
                    amount = lockByItem.Amount;
                }

                bool success = ItemSystem.Instance.TryUseItem(lockByItem.Item, amount); // It is supposed that failure is not possible here

                if (success == false)
                {
                    Debug.LogError("Failed to use item " + lockByItem.Item.name + " in response " + playerResponse.name);
                }

                // Transfer item to NPC

                if (lockByItem.TransferToNpc)
                {
                    BotScript botScript;

                    if (lockByItem.NpcTagToTransferTo != 0)
                    {
                        botScript = UsefulFunctions.BotScriptWithTag(lockByItem.NpcTagToTransferTo);
                    }
                    else
                    {
                        DialogueableNpcScript dialogueableNpcScript =
                            DialogueSystem.Instance.MainDialogueableNpcScriptInDialogue;

                        if (dialogueableNpcScript == null)
                        {
                            Debug.LogError("No dialogueable NPC in dialogue! Can not determine the bot to transfer the item to.");
                            return;
                        }

                        botScript = dialogueableNpcScript.GetComponent<BotScript>();
                    }

                    BotInventoryScript botInventoryScript = botScript.GetComponent<BotInventoryScript>();

                    if (botInventoryScript == null)
                    {
                        Debug.LogError("Bot " + botScript.name + " does not have an inventory!");
                        return;
                    }

                    bool transferSuccess = botInventoryScript.TryAddItem(lockByItem.Item, amount);

                    if (transferSuccess == false)
                    {
                        Debug.LogError("Failed to transfer item " + lockByItem.Item.name + " to bot " + botScript.name);
                    }
                }
            }
        }

        foreach (LockByNpcItem lockByItem in playerResponse.LocksByNpcItems)
        {
            if (lockByItem.UseOnChoice)
            {
                BotScript botScript;

                if (lockByItem.NpcTag != 0)
                {
                    botScript = UsefulFunctions.BotScriptWithTag(lockByItem.NpcTag);
                }
                else
                {
                    DialogueableNpcScript dialogueableNpcScript =
                        DialogueSystem.Instance.MainDialogueableNpcScriptInDialogue;

                    if (dialogueableNpcScript == null)
                    {
                        Debug.LogError("No dialogueable NPC in dialogue! Can not determine the bot inventory to use.");
                        return;
                    }

                    botScript = dialogueableNpcScript.GetComponent<BotScript>();
                }

                BotInventoryScript botInventoryScript = botScript.GetComponent<BotInventoryScript>();

                if (botInventoryScript == null)
                {
                    Debug.LogError("Bot " + botScript.name + " does not have an inventory!");
                    return;
                }

                ItemCell itemCell = botInventoryScript.ItemCells.Find(cell => cell.Item == lockByItem.Item);

                if (itemCell == null || itemCell.CurrentAmount < lockByItem.Amount)
                {
                    Debug.LogError("Bot " + botScript.name + " does not have enough item " + lockByItem.Item.name);
                    return;
                }

                bool success = botInventoryScript.TryUseItem(lockByItem.Item, lockByItem.Amount); // It is supposed that failure is not possible here

                if (success == false)
                {
                    Debug.LogError("Failed to remove item " + lockByItem.Item.name + " from bot " + botScript.name);
                }

                // Transfer item to player

                if (lockByItem.TransferToPlayer)
                {
                    bool transferSuccess = ItemSystem.Instance.TryAddItem(lockByItem.Item, lockByItem.Amount);

                    if (transferSuccess == false)
                    {
                        Debug.LogError("Failed to transfer item " + lockByItem.Item.name + " to player");
                    }
                }
            }
        }
    }
}
