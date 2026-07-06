using System.Collections.Generic;
using Kit.Dialogue;
using Kit.Interaction;
using Kit.Lines;
using Kit.Saving;
using UnityEngine;

public class ResidentialBuildingRoofLevelAreaScript : LevelAreaScript, ISaveable
{
    [SerializeField]
    private List<GameObject> _ropes = new();
    [SerializeField]
    private GameObject _bathTub;

    private bool _tortureSceneActivated;
    private bool _ropesCut;
    private bool _leftScene;

    protected override void DialogueWillExecute(DialogueStarter dialogueStarter, DialogueableNpcScript dialogueableNpcScript)
    {
        if (dialogueStarter.DialogueStarterName == "captured_by_bandits_dialogue_starter")
        {
            _tortureSceneActivated = true;

            foreach (GameObject rope in _ropes)
            {
                rope.SetActive(true);
            }

            _bathTub.SetActive(true);

            List<BotScript> thugScripts = new List<BotScript>();
            thugScripts.Add(UsefulFunctions.BotScriptWithTag(608));
            thugScripts.Add(UsefulFunctions.BotScriptWithTag(609));

            thugScripts[0].WipeAllTemporaryActions();
            thugScripts[1].WipeAllTemporaryActions();
            thugScripts[0].AddTemporaryActionLast(new Action(ActionState.Custom, new Vector2(81f, 132f), 
                0f, Direction.Left, "bandit_holding_knife", true, 
                "Bot_Custom_1", ActionState.Standing));
            thugScripts[1].AddTemporaryActionLast(new Action(ActionState.Standing, new Vector2(82f, 132f),
                direction: Direction.Left));
        }
    }

    protected override void DialogueHasExited(DialogueStarter dialogueStarter, ScriptableObject lastNode, bool force = false)
    {
        // Ending the main dialogue
        if (lastNode is NpcResponse npcResponse)
        {
            if (npcResponse.NpcResponseName is "captured_by_bandits_npc2_we_fear_but_we_are_under_servelat_response"
                or "captured_by_bandits_npc2_no_freelancers_response") // The player will be cut free
            {
                foreach (GameObject rope in _ropes)
                {
                    rope.SetActive(false);
                }

                _bathTub.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;

                _ropesCut = true;

                MusicLevelController.Instance.gameObject.SetActive(true);
            }
            else if (npcResponse.NpcResponseName is "captured_by_bandits_npc2_understandable_response" or
                     "captured_by_bandits_npc2_kosyan_black_assed_response") // Other thugs will come
            {
                List<BotScript> thugScripts = new List<BotScript>();
                thugScripts.Add(UsefulFunctions.BotScriptWithTag(608));
                thugScripts.Add(UsefulFunctions.BotScriptWithTag(609));

                List<BotScript> otherThugScripts = new List<BotScript>();
                otherThugScripts.Add(UsefulFunctions.BotScriptWithTag(610));
                otherThugScripts.Add(UsefulFunctions.BotScriptWithTag(611));

                otherThugScripts[0].Spawn(new Vector2(93.2f, 132f));
                otherThugScripts[0].DialogueableNpcScript.TalkToLinePack.GetDialogueStarterWithName(
                    "captured_by_bandits_finish_starter").Execute(otherThugScripts[0].DialogueableNpcScript);

                otherThugScripts[1].Spawn(new Vector2(94.2f, 132f));

                otherThugScripts[0].AddTemporaryActionLast(new Action(ActionState.Standing,
                    otherThugScripts[0].Position(), timeForExecution: 99f, direction: Direction.Left));
                otherThugScripts[1].AddTemporaryActionLast(new Action(ActionState.Standing,
                    otherThugScripts[1].Position(), timeForExecution: 99f, direction: Direction.Left));

                MusicLevelController.Instance.gameObject.SetActive(true);
            }
        }

        // Ending the additional dialogue
        if (dialogueStarter.DialogueStarterName == "captured_by_bandits_finish_starter")
        {
            List<BotScript> thugScripts = new List<BotScript>();
            thugScripts.Add(UsefulFunctions.BotScriptWithTag(608));
            thugScripts.Add(UsefulFunctions.BotScriptWithTag(609));
            thugScripts.Add(UsefulFunctions.BotScriptWithTag(610));
            thugScripts.Add(UsefulFunctions.BotScriptWithTag(611));

            for (int i = 0; i < thugScripts.Count; i++)
            {
                thugScripts[i].WipeAllTemporaryActions();
            }

            thugScripts[0].ReturnToBaseAction();
            thugScripts[1].ReturnToBaseAction();
        }
    }

    public override void LinesWrapperHasEnded(LinesWrapper linesWrapper, TalkingScript talkingScript)
    {
        if (linesWrapper.LastLineName() == "captured_by_bandits_npc_door_baton_1")
        {
            BotScript banditWithKnife = UsefulFunctions.BotScriptWithTag(608);
            banditWithKnife.WipeAllTemporaryActions();
            banditWithKnife.AddTemporaryActionLast(new Action(ActionState.Standing, banditWithKnife.Position(), timeForExecution: 99f, direction: Direction.Right));
        }
        else if (linesWrapper.LastLineName() == "captured_by_bandits_npc_door_hello_0")
        {
            BotScript otherBandit = UsefulFunctions.BotScriptWithTag(609);
            otherBandit.SetIsFlipped(false);
        }
        else if (linesWrapper.LastLineName() == "captured_by_bandits_npc_1_whom_did_you_call_faggot_0")
        {
            BotScript otherBandit = UsefulFunctions.BotScriptWithTag(609);
            otherBandit.SetIsFlipped(true);
        }
    }

    protected override void TriggerSpaceHasFired(TriggerSpaceScript triggerSpaceScript, GameObject initiatorObject)
    {
        if (triggerSpaceScript.TriggerName == "leave_torture_scene" &&
            _tortureSceneActivated && _ropesCut && !_leftScene)
        {
            _leftScene = true;

            List<BotScript> allThugScripts = new List<BotScript>();
            allThugScripts.Add(UsefulFunctions.BotScriptWithTag(608));
            allThugScripts.Add(UsefulFunctions.BotScriptWithTag(609));
            allThugScripts.Add(UsefulFunctions.BotScriptWithTag(610));
            allThugScripts.Add(UsefulFunctions.BotScriptWithTag(611));

            for (int i = 0; i < allThugScripts.Count; i++)
            {
                allThugScripts[i].Despawn(new Vector2(28f + i, 50.85f));
            }
        }
    }

    public void Save()
    {
        SaveSystem.SavePrefs.SetBool("ResidentialBuildingRoof" + "TortureSceneActivated", _tortureSceneActivated, sceneSensitive: true);
        SaveSystem.SavePrefs.SetBool("ResidentialBuildingRoof" + "RopesCut", _ropesCut, sceneSensitive: true);
        SaveSystem.SavePrefs.SetBool("ResidentialBuildingRoof" + "LeftScene", _leftScene, sceneSensitive: true);
    }

    public void Load()
    {
        _tortureSceneActivated = SaveSystem.SavePrefs.GetBool("ResidentialBuildingRoof" + "TortureSceneActivated", sceneSensitive: true);
        _ropesCut = SaveSystem.SavePrefs.GetBool("ResidentialBuildingRoof" + "RopesCut", sceneSensitive: true);
        _leftScene = SaveSystem.SavePrefs.GetBool("ResidentialBuildingRoof" + "LeftScene", sceneSensitive: true);

        if (_leftScene || _ropesCut)
        {
            foreach (GameObject rope in _ropes)
            {
                rope.SetActive(false);
            }

            _bathTub.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;
            return;
        }

        if (_tortureSceneActivated)
        {
            foreach (GameObject rope in _ropes)
            {
                rope.SetActive(true);
            }

            _bathTub.SetActive(true);
        }
    }
}
