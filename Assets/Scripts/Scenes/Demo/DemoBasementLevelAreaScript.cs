using System.Collections;
using Kit.Camera;
using Kit.Dialogue;
using Kit.Effects;
using Kit.Lines;
using UnityEngine;

public class DemoBasementLevelAreaScript : LevelAreaScript
{
    [SerializeField]
    private GameObject _gunOnTable;
    [SerializeField]
    private GameObject _knifeOnTable;
    [SerializeField]
    private AudioSource _punchSound;
    [SerializeField]
    private AudioSource _spitSound;
    [SerializeField]
    private AudioSource _dialTonesSound;
    [SerializeField]
    private AudioSource _couldNotReachSound;

    // public override bool PlayerWillDie(HumanoidScript attackerScript) // TODO: Fix and implement
    // {
    //     return false;
    // }

    protected override void Start()
    {
        base.Start();

        CameraScript.Main.SetDesiredCameraPosition(new Vector2(2.5f, 1f));

        PlayerScript.Instance.SetFrozenState(FrozenState.Cutscene);

        BotScript tolyaScript = UsefulFunctions.BotScriptWithTag(100);
        tolyaScript.DialogueableNpcScript.TalkToLinePack.GetDialogueStarterWithName("Demo_TortureInterrogation_dialogue_starter"
            ).Execute(tolyaScript.DialogueableNpcScript);
        DialogueSystem.Instance.SetCustomCameraPosition(new Vector2(2.5f, 1f));

        tolyaScript.AddTemporaryActionFirst(new Action(ActionState.Custom, new Vector2(), 
            float.PositiveInfinity, Direction.Left, "", true,
            animationName: "Bot_Custom_Smoking", actsAsActionState: ActionState.Standing));
        PlayerScript.Instance.WipeAllTemporaryActions();
        PlayerScript.Instance.AddTemporaryActionFirst(new Action(ActionState.Custom, new Vector2(), 
            float.PositiveInfinity, Direction.Left, "", true,
            animationName: "Custom_TiedUp", actsAsActionState: ActionState.Standing));
    }

    public override void LinesWrapperHasEnded(LinesWrapper linesWrapper, TalkingScript talkingScript)
    {
        if (linesWrapper.LastLineName() == "Demo_TortureInterrogation_tolik_opening_1")
        {
            BotScript tolyaScript = UsefulFunctions.BotScriptWithTag(100);
            tolyaScript.WipeAllTemporaryActions();
            tolyaScript.AddTemporaryActionFirst(new Action(ActionState.Custom, new Vector2(), 
                float.PositiveInfinity, Direction.Right, "", true,
                animationName: "Bot_Custom_Smoking", actsAsActionState: ActionState.Standing));
        }
        else if (linesWrapper.LastLineName() == "Demo_TortureInterrogation_serega_notices_anton_0")
        {
            StartCoroutine(BanditsGoingCloser());
        }
        else if (linesWrapper.LastLineName() == "Demo_TortureInterrogation_serega_tells_tolik_wait_2" ||
                 linesWrapper.LastLineName() == "Demo_TortureInterrogation_serega_says_anton_lying_2")
        {
            StartCoroutine(TolikPunchesPlayerCoroutine());
        }
        else if (linesWrapper.LastLineName() == "Demo_TortureInterrogation_lisov_dial_tone_0")
        {
            BotScript seryogaScript = UsefulFunctions.BotScriptWithTag(101);
            seryogaScript.WipeAllTemporaryActions();

            seryogaScript.AddTemporaryActionLast(new Action(ActionState.Custom, new Vector2(1.5f, -0.15f), 
                float.PositiveInfinity, Direction.Right, "", true,
                animationName: "Bot_Custom_Sitting", actsAsActionState: ActionState.Standing));
        }
        else if (linesWrapper.LastLineName() == "Demo_TortureInterrogation_lisov_dial_tone_0")
        {
            CallerNpcScript.Instance.Hide();
        }
    }

    public override void LineHasBeenReceived(Line line, TalkingScript talkingScript)
    {
        if (line.LineName == "Demo_TortureInterrogation_serega_calls_lisov_1")
        {
            BotScript seryogaScript = UsefulFunctions.BotScriptWithTag(101);
            seryogaScript.WipeAllTemporaryActions();

            seryogaScript.AddTemporaryActionLast(new Action(ActionState.Custom, new Vector2(1.5f, -0.15f), 
                float.PositiveInfinity, Direction.Right, "", true,
                animationName: "Bot_Custom_1", actsAsActionState: ActionState.Standing));

            _dialTonesSound.Play();
        }
        else if (line.LineName == "Demo_TortureInterrogation_lisov_dial_tone_0")
        {
            StartCoroutine(CouldNotReachSoundsCoroutine());
        }
    }

    private IEnumerator CouldNotReachSoundsCoroutine()
    {
        _dialTonesSound.Play();

        yield return new WaitForSeconds(1f);

        _dialTonesSound.Play();

        yield return new WaitForSeconds(1f);

        _couldNotReachSound.Play();
    }

    protected override void PlayerResponseWillBeChosen(PlayerResponse playerResponse)
    {
        if (playerResponse.PlayerResponseName == "Demo_TortureInterrogation_player_spits_response")
        {
            StartCoroutine(PlayerSpitsCoroutine());
        }
    }

    protected override void DialogueHasExited(DialogueStarter dialogueStarter, ScriptableObject lastNode, bool force = false)
    {
        if (lastNode is NpcResponse npcResponse)
        {
            if (npcResponse.NpcResponseName == "Demo_TortureInterrogation_tolik_shoots_anton_response")
            {
                StartCoroutine(TolikExecutesWithGunCoroutine());
            }
            else if (npcResponse.NpcResponseName is "Demo_TortureInterrogation_tolik_stabs_anton_response" or
                     "Demo_TortureInterrogation_tolik_stabs_anton2_response" or "Demo_TortureInterrogation_tolik_stabs_anton3_response")
            {
                StartCoroutine(TolikExecutesWithKnifeCoroutine());
            }
        }
    }

    private IEnumerator BanditsGoingCloser()
    {
        DialogueSystem.Instance.PauseDialogue();
        BotScript tolyaScript = UsefulFunctions.BotScriptWithTag(100);
        tolyaScript.WipeAllTemporaryActions();

        BotScript seryogaScript = UsefulFunctions.BotScriptWithTag(101);
        seryogaScript.WipeAllTemporaryActions();

        tolyaScript.AddTemporaryActionLast(new Action(ActionState.Walking, new Vector2(3f, -0.15f), 
            0f, Direction.Right, "", true));
        tolyaScript.AddTemporaryActionLast(new Action(ActionState.Standing, new Vector2(3f, -0.15f), 
            float.PositiveInfinity, Direction.Right, "", true));

        seryogaScript.AddTemporaryActionLast(new Action(ActionState.Walking, new Vector2(1.5f, -0.15f),
            0f, Direction.Right, "", true));
        seryogaScript.AddTemporaryActionLast(new Action(ActionState.Custom, new Vector2(1.5f, -0.15f), 
            float.PositiveInfinity, Direction.Right, "", true,
            animationName: "Bot_Custom_Sitting", actsAsActionState: ActionState.Standing));
        DialogueSystem.Instance.SetCustomCameraPosition(new Vector2(3f, 0.8f));
        CameraScript.Main.SetDesiredCameraSize(2.75f);

        yield return new WaitForSeconds(3f);

        DialogueSystem.Instance.UnpauseDialogue();
    }

    private IEnumerator TolikPunchesPlayerCoroutine()
    {
        DialogueSystem.Instance.PauseDialogue();

        DialogueSystem.Instance.SetCustomCameraPosition(new Vector2(3.2f, 0.7f));
        CameraScript.Main.SetDesiredCameraSize(2.5f);

        yield return new WaitForSeconds(0.5f);

        BotScript tolyaScript = UsefulFunctions.BotScriptWithTag(100);
        tolyaScript.AddTemporaryActionFirst(new Action(ActionState.Custom, new Vector2(3.2f, -0.15f), 
            timeForExecution: 0.4f, direction: Direction.Right, isProtected: true,
            actsAsActionState: ActionState.Standing, animationName: "Bot_QuickAttack"));
        tolyaScript.AddTemporaryActionFirst(new Action(ActionState.Custom, new Vector2(3.2f, -0.15f), 
            timeForExecution: 0.4f, direction: Direction.Right, isProtected: true,
            actsAsActionState: ActionState.Standing, animationName: "Bot_PrepareToQuickAttack"));
        tolyaScript.AddTemporaryActionFirst(new Action(ActionState.Walking, new Vector2(3.2f, -0.15f), 
            0f, Direction.Right, "", true));

        yield return new WaitForSeconds(0.8f);

        CameraScript.TriggerScreenShakeAll(0.3f, 0.4f);
        _punchSound.Play();

        yield return new WaitForSeconds(0.2f);

        EffectsScript.Instance.WakingUpBlackScreenTransition.Play();

        DialogueSystem.Instance.SetCustomCameraPosition(new Vector2(3f, 0.8f));
        CameraScript.Main.SetDesiredCameraSize(2.75f);

        yield return new WaitForSeconds(0.2f);

        DialogueSystem.Instance.UnpauseDialogue();
    }

    private IEnumerator PlayerSpitsCoroutine()
    {
        DialogueSystem.Instance.PauseDialogue();

        PlayerScript.Instance.WipeAllTemporaryActions();
        PlayerScript.Instance.AddTemporaryActionFirst(new Action(ActionState.Custom, new Vector2(), 
            float.PositiveInfinity, Direction.Left, "", true,
            animationName: "Custom_TiedUp", actsAsActionState: ActionState.Standing));
        PlayerScript.Instance.AddTemporaryActionFirst(new Action(ActionState.Custom, new Vector2(), 
            1.33f, Direction.Left, "", true,
            animationName: "Custom_TiedUpSpitting", actsAsActionState: ActionState.Standing));

        yield return new WaitForSeconds(0.33f);

        _spitSound.Play();

        yield return new WaitForSeconds(1f);

        DialogueSystem.Instance.UnpauseDialogue();
    }

    private IEnumerator TolikExecutesWithGunCoroutine()
    {
        PlayerScript.Instance.SetFrozenState(FrozenState.Cutscene);

        RangedCombatBotScript tolikScript = UsefulFunctions.BotScriptWithTag(100) as RangedCombatBotScript;

        tolikScript.WipeAllTemporaryActions();
        tolikScript.AddTemporaryActionLast(new Action(ActionState.Standing, tolikScript.Position(), 0.5f, Direction.Left, "", true));
        tolikScript.AddTemporaryActionLast(new Action(ActionState.Custom, tolikScript.Position(), 1f, Direction.Right, "", true, animationName: "Bot_Aiming_WithGun_Straight", ActionState.Standing));
        tolikScript.AddTemporaryActionLast(new Action(ActionState.Standing, tolikScript.Position(), float.PositiveInfinity, Direction.Right, "", true));

        yield return new WaitForSeconds(0.5f);

        tolikScript.SetShowGunByDefault(true);
        _gunOnTable.SetActive(false);

        yield return new WaitForSeconds(1f);

        tolikScript.ForceShoot(PlayerScript.Instance.Position());
    }

    private IEnumerator TolikExecutesWithKnifeCoroutine()
    {
        PlayerScript.Instance.SetFrozenState(FrozenState.Cutscene);

        BotScript tolikScript = UsefulFunctions.BotScriptWithTag(100);

        tolikScript.WipeAllTemporaryActions();
        tolikScript.AddTemporaryActionLast(new Action(ActionState.Standing, tolikScript.Position(), 0.5f, Direction.Left, "", true));
        tolikScript.AddTemporaryActionLast(new Action(ActionState.Custom, tolikScript.Position(), 0.5f, Direction.Right, "", true, animationName: "Bot_Custom_1", ActionState.Standing));
        tolikScript.AddTemporaryActionLast(new Action(ActionState.Custom, tolikScript.Position(), float.PositiveInfinity, Direction.Right, "", true, animationName: "Bot_Custom_3", ActionState.Standing));

        yield return new WaitForSeconds(0.5f);

        _knifeOnTable.SetActive(false);

        yield return new WaitForSeconds(0.5f);

        PlayerScript.Instance.Die();
    }
}
