using System.Collections;
using Kit.Dialogue;
using Kit.Effects;
using Kit.Lines;
using Kit.Saving;
using UnityEngine;

public class MeatShopLevelAreaScript : LevelAreaScript, ISaveable
{
    [SerializeField]
    private ConversationScript _servelatConversationScript;

    [SerializeField]
    private GameObject _carpetObject;
    [SerializeField]
    private VentilationScript _ventilationScript;

    private BotScript _servelatScript;
    private BotScript _dimaScript;

    private bool _isCarpetRemoved;

    protected override void Start()
    {
        base.Start();

        _servelatScript = UsefulFunctions.BotScriptWithTag(900);
        _dimaScript = UsefulFunctions.BotScriptWithTag(901);
    }

    private void SendDimaToEnterance()
    {
        _dimaScript.WipeAllTemporaryActions();
        _dimaScript.AddTemporaryActionFirst(new Action(ActionState.Standing, new Vector2(127f, -9.165f), float.MaxValue, Direction.Left));
    }

    public override void LinesWrapperHasEnded(LinesWrapper linesWrapper, TalkingScript talkingScript)
    {
        if (linesWrapper.LastLineName() == "servelat_intro_servelat_negative_carpet_0")
        {
            _carpetObject.SetActive(false);
            _ventilationScript.enabled = true;
            _isCarpetRemoved = true;

            SendDimaToEnterance();
        }
        else if (linesWrapper.LastLineName() == "servelat_intro_servelat_rude_response_0")
        {
            SendDimaToEnterance();
        }
        else if (linesWrapper.LastLineName() == "servelat_intro_servelat_greeting_0")
        {
            StartCoroutine(GetPlayerToThePosition());
        }
        else if (linesWrapper.LastLineName() == "servelat_intro_servelat_check_south_colleagues_0")
        {
            NotebookSystem.Instance.NoteWithName("BerevskyArea_Fact_cervelat_advice_note")?.Use();
        }
        else if (linesWrapper.LastLineName() == "servelat_intro_servelat_dima_is_right_1" ||
                 linesWrapper.LastLineName() == "servelat_intro_servelat_wrong_major_1")
        {
            _dimaScript.PlayerRelationship.SetViewTowards(ViewTowards.AttackOnSight);
            _servelatScript.PlayerRelationship.SetViewTowards(ViewTowards.AttackOnSight);

            ((RangedCombatBotScript)_dimaScript).SetShootStage(ShootStage.Aiming);
        }
    }

    protected override void DialogueHasExited(DialogueStarter dialogueStarter, ScriptableObject lastNode, bool force = false)
    {
        if (lastNode is PlayerResponse playerResponse)
        {
            if (playerResponse.PlayerResponseName == "servelat_intro_player_agree_to_leave_response")
            {
                PlayerScript.Instance.Teleport(new Vector2(126f, 100.5f), true);
                EffectsScript.Instance.BlackScreenTransition.Play();
            }
        }
    }

    private IEnumerator GetPlayerToThePosition()
    {
        DialogueSystem.Instance.PauseDialogue();

        PlayerScript.Instance.WipeAllTemporaryActions();
        PlayerScript.Instance.AddTemporaryActionFirst(new Action(ActionState.Standing, new Vector2(124f, -9.165f), 1f, Direction.Left));
        PlayerScript.Instance.AddTemporaryActionFirst(new Action(ActionState.Walking, new Vector2(124f, -9.165f), 0f, Direction.Left));

        // Wait until player reaches the position or 3 seconds pass

        for (float i = 0f; i < 3f; i += Time.deltaTime)
        {
            if (Vector2.Distance(PlayerScript.Instance.Position(), new Vector2(124f, -9.165f)) < 0.1f)
            {
                break;
            }

            yield return null;
        }

        DialogueSystem.Instance.UnpauseDialogue();
    }

    protected override void PlayerVisibilityTriggerHasFired(PlayerVisibilityTriggerScript playerVisibilityTriggerScript)
    {
        if (playerVisibilityTriggerScript.PlayerVisibilityTriggerName == "servelat_intro_trigger")
        {
            _servelatScript.DialogueableNpcScript.TalkToLinePack.GetDialogueStarterWithName("servelat_intro_dialogue_starter").Execute(_servelatScript.DialogueableNpcScript);

            _servelatConversationScript.Outdate();
        }
    }

    public void Save()
    {
        SaveSystem.SavePrefs.SetBool("MeatShopIsCarpetRemoved", _isCarpetRemoved, sceneSensitive: true);
    }

    public void Load()
    {
        _isCarpetRemoved = SaveSystem.SavePrefs.GetBool("MeatShopIsCarpetRemoved", sceneSensitive: true);

        if (_isCarpetRemoved)
        {
            _carpetObject.SetActive(false);
            _ventilationScript.enabled = true;
        }
    }
}
