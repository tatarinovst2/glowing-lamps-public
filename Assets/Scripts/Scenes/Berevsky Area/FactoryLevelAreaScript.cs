using Kit.Dialogue;
using UnityEngine;

public class FactoryLevelAreaScript : LevelAreaScript
{
    protected override void BaseActionHasStarted(BotScript botScript)
    {
        BotScript botScript309 = UsefulFunctions.BotScriptWithTag(309);
        BotScript botScript311 = UsefulFunctions.BotScriptWithTag(311);

        if (botScript.BotTag == 309 && botScript311.IsExecutingBaseAction())
        {
            SendBot311ToLeisureRoom();
        }
        else if (botScript.BotTag == 311 && botScript309.IsExecutingBaseAction())
        {
            SendBot309ToLeisureRoom();
        }
    }

    protected override void ConversationHasExited(ConversationScript conversationScript, bool forced = false)
    {
        if (conversationScript.ConversationName == "servelat_basement_guards")
        {
            SendBot311ToLeisureRoom();
        }
    }

    private void SendBot309ToLeisureRoom()
    {
        BotScript botScript = UsefulFunctions.BotScriptWithTag(309);

        if (botScript.State is State.Dead or State.Unconscious)
        {
            return;
        }

        Vector2 leisureRoomPosition = new Vector2(166.5f, -9.15f);
        Vector2 defaultPosition = new Vector2(169f, -29.15f);

        botScript.WipeAllTemporaryActions();
        botScript.AddTemporaryActionLast(new Action(ActionState.Walking, leisureRoomPosition, isProtected: true));
        botScript.AddTemporaryActionLast(new Action(ActionState.Standing, leisureRoomPosition, isProtected: true,
            direction: Direction.Left, timeForExecution: 180f));
        botScript.AddTemporaryActionLast(new Action(ActionState.Walking, defaultPosition, isProtected: true, actionName: "returned_to_default_position_309"));
    }

    private void SendBot311ToLeisureRoom()
    {
        BotScript botScript = UsefulFunctions.BotScriptWithTag(311);

        if (botScript.State is State.Dead or State.Unconscious)
        {
            return;
        }

        Vector2 leisureRoomPosition = new Vector2(167f, -9.15f);
        Vector2 defaultPosition = new Vector2(169f, -29.15f);

        botScript.WipeAllTemporaryActions();
        botScript.AddTemporaryActionLast(new Action(ActionState.Walking, leisureRoomPosition, isProtected: true));
        botScript.AddTemporaryActionLast(new Action(ActionState.Standing, leisureRoomPosition, isProtected: true,
            direction: Direction.Right, timeForExecution: 1f));
        botScript.AddTemporaryActionLast(new Action(ActionState.Sleeping, leisureRoomPosition, isProtected: true,
            direction: Direction.Right, timeForExecution: 180f));
        botScript.AddTemporaryActionLast(new Action(ActionState.Standing, leisureRoomPosition, isProtected: true,
            direction: Direction.Right, timeForExecution: 2f));
        botScript.AddTemporaryActionLast(new Action(ActionState.Walking, defaultPosition, isProtected: true, actionName: "returned_to_default_position_311"));
    }
}
