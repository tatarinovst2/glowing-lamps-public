using System.Collections.Generic;
using Kit.Dialogue;
using Kit.Items;
using Kit.Messages;
using Kit.UI;
using UnityEngine;

public class GLChooserMenuScript : ChooserMenuScript
{
    protected override List<PlayerResponse> FilterPlayerResponses(List<PlayerResponse> playerResponses)
    {
        List<PlayerResponse> filteredPlayerResponses = new List<PlayerResponse>();

        foreach (PlayerResponse playerResponse in playerResponses)
        {
            if (playerResponse.IsHidden == false && (playerResponse.IsLockedByItems() == false || playerResponse.ShowResponseIfLockedByItems) &&
                (IsLockedByNpcItems(playerResponse) == false || playerResponse.ShowResponseIfLockedByItems))
            {
                filteredPlayerResponses.Add(playerResponse);
            }
        }

        return filteredPlayerResponses;
    }

    protected override void Action(int buttonNumber)
    {
        if (ButtonAction != null)
        {
            UIAudioSource.Instance.Play(ButtonAction);
        }

        if (IsLockedByNpcItems(PlayerResponses[buttonNumber]))
        {
            MessageSystem.Instance.ShowMessage(GetLockByNpcReason(PlayerResponses[buttonNumber]));
            return;
        }

        base.Action(buttonNumber);
    }

    protected override void UpdateStates()
    {
        base.UpdateStates();

        for (int i = 0; i < PlayerResponses.Count; i++)
        {
            if (IsLockedByNpcItems(PlayerResponses[i]))
            {
                if (ChosenElementNumber == i)
                {
                    UIButtonScripts[i].SetState(ButtonPresenterState.TertiaryChosen);
                }
                else
                {
                    UIButtonScripts[i].SetState(ButtonPresenterState.Tertiary);
                }
            }
        }
    }

    private bool IsLockedByNpcItems(PlayerResponse playerResponse)
    {
        foreach (LockByNpcItem lockByNpcItem in playerResponse.LocksByNpcItems)
        {
            BotInventoryScript botInventoryScript;

            if (lockByNpcItem.NpcTag == 0)
            {
                DialogueableNpcScript dialogueableNpcScript =
                    DialogueSystem.Instance.MainDialogueableNpcScriptInDialogue;

                if (dialogueableNpcScript == null)
                {
                    Debug.LogError("No dialogueable NPC in dialogue! Can not determine the bot to transfer the item to.");
                    return false;
                }

                BotScript botScript = dialogueableNpcScript.GetComponent<BotScript>();
                botInventoryScript = botScript.BotInventoryScript;
            }
            else
            {
                BotScript botScript = UsefulFunctions.BotScriptWithTag(lockByNpcItem.NpcTag);
                botInventoryScript = botScript.BotInventoryScript;
            }

            if (botInventoryScript == null)
            {
                Debug.LogError("Bot " + botInventoryScript.name + " does not have an inventory!");
                return false;
            }

            ItemCell itemCell = botInventoryScript.ItemCells.Find(cell => cell.Item == lockByNpcItem.Item);

            if (itemCell == null || itemCell.CurrentAmount < lockByNpcItem.Amount)
            {
                return true;
            }
        }

        return false;
    }

    private string GetLockByNpcReason(PlayerResponse playerResponse)
    {
        Message notEnoughItemMessage = MessageSystem.Instance.GetMessage("npc_has_not_enough_item");
        List<string> blockingItems = new List<string>();

        foreach (LockByNpcItem lockByItem in playerResponse.LocksByNpcItems)
        {
            BotInventoryScript botInventoryScript;

            if (lockByItem.NpcTag == 0)
            {
                DialogueableNpcScript dialogueableNpcScript =
                    DialogueSystem.Instance.MainDialogueableNpcScriptInDialogue;

                if (dialogueableNpcScript == null)
                {
                    Debug.LogError("No dialogueable NPC in dialogue! Can not determine the bot to transfer the item to.");
                    return null;
                }

                BotScript botScript = dialogueableNpcScript.GetComponent<BotScript>();
                botInventoryScript = botScript.BotInventoryScript;
            }
            else
            {
                BotScript botScript = UsefulFunctions.BotScriptWithTag(lockByItem.NpcTag);
                botInventoryScript = botScript.BotInventoryScript;
            }

            if (botInventoryScript == null)
            {
                Debug.LogError("Bot " + botInventoryScript.name + " does not have an inventory!");
                return null;
            }

            ItemCell itemCell = botInventoryScript.ItemCells.Find(cell => cell.Item == lockByItem.Item);

            if (itemCell == null || itemCell.CurrentAmount < lockByItem.Amount)
            {
                blockingItems.Add(lockByItem.Item.TextData.StringForCurrentLanguage());
            }
        }

        return notEnoughItemMessage.TextData.StringForCurrentLanguage().Trim() + " " + string.Join(", ", blockingItems);
    }

    // TODO: Move normal methods here or to its parent class from PlayerResponse
}
