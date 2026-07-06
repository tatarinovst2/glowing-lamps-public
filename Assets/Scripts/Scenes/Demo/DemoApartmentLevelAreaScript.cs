using System.Collections;
using Kit.Camera;
using Kit.Dialogue;
using Kit.Effects;
using Kit.Interaction;
using Kit.Lines;
using Kit.Saving;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DemoApartmentLevelAreaScript : LevelAreaScript, ISaveable
{
    [SerializeField]
    private WalkieTalkieScript _walkieTalkie;
    [SerializeField]
    private StaticCameraModeScript _staticCameraMode;
    [SerializeField]
    private TriggerSpaceScript _haveToAnswerPhoneScript;
    [SerializeField]
    private Line _haveToAnswerPhoneLine;
    [SerializeField]
    private Line _haveToGetDressedLine;

    private bool _haveAnsweredPhone = false;

    public override void WillNotLoadSave()
    {
        StartCoroutine(WakingUpCoroutine());
    }

    private IEnumerator WakingUpCoroutine()
    {
        PlayerScript.Instance.WipeAllTemporaryActions();

        PlayerScript.Instance.AddTemporaryActionLast(new Action(ActionState.Sleeping, PlayerScript.Instance.gameObject.transform.position, 2f, Direction.Right, "", true));
        PlayerScript.Instance.AddTemporaryActionLast(new Action(ActionState.Custom, PlayerScript.Instance.gameObject.transform.position, 2f, Direction.Right, "", true, actsAsActionState: ActionState.Standing, animationName: "Player_GetsUpFromSleep"));
        PlayerScript.Instance.AddTemporaryActionLast(new Action(ActionState.Custom, PlayerScript.Instance.gameObject.transform.position, 1f, Direction.Right, "", true, actsAsActionState: ActionState.Standing, animationName: "Custom_Sitting"));
        CameraScript.Main.SetDesiredCameraPosition(new Vector2(PlayerScript.Instance.gameObject.transform.position.x, PlayerScript.Instance.Position().y + 1f));
        PlayerScript.Instance.SetFrozenState(FrozenState.Cutscene);
        _walkieTalkie.Activate("DemoLisovTaskDialogue_starter");
        yield return new WaitForSeconds(5f);

        PlayerScript.Instance.WipeAllTemporaryActions();
        PlayerScript.Instance.SetFrozenState(FrozenState.None);
    }

    protected override void DialogueWillExecute(DialogueStarter dialogueStarter, DialogueableNpcScript dialogueableNpcScript)
    {
        base.DialogueWillExecute(dialogueStarter, dialogueableNpcScript);

        if (dialogueStarter.DialogueStarterName == "DemoLisovTaskDialogue_starter")
        {
            _haveToAnswerPhoneScript.SetIsAbleToFire(false);
            _haveAnsweredPhone = true;
        }
    }

    protected override void TriggerDoorHasFired(TriggerDoorScript triggerDoorScript)
    {
        if (triggerDoorScript.TriggerDoorName == "to_mission_trigger")
        {
            if (_haveAnsweredPhone == false)
            {
                PlayerDialogueableScript.Instance.SayLinesWrapper(_haveToAnswerPhoneLine);
                return;
            }

            if (OutfitSystem.Instance.CurrentOutfit.OutfitName.Contains("Naked"))
            {
                PlayerDialogueableScript.Instance.SayLinesWrapper(_haveToGetDressedLine);
                return;
            }

            StartCoroutine(LevelEndCoroutine());
        }
    }

    public void Save()
    {
        SaveSystem.SavePrefs.SetBool("DemoApartmentHaveAnsweredPhone", _haveAnsweredPhone);
    }

    public void Load()
    {
        _haveAnsweredPhone = SaveSystem.SavePrefs.GetBool("DemoApartmentHaveAnsweredPhone", false);
        _haveToAnswerPhoneScript.SetIsAbleToFire(!_haveAnsweredPhone);
    }

    // public override void WillNotLoadSave()
    // {
    //     StartCoroutine(ExecuteLisovCall());
    // }
    //
    // private IEnumerator ExecuteLisovCall()
    // {
    //     yield return new WaitForSeconds(0.1f);
    //
    //     CameraScript.Main.SetDesiredCameraPosition(new Vector2(PlayerScript.Instance.gameObject.transform.position.x, PlayerScript.Instance.Position().y + 1f));
    //     CallSystem.ExecuteRadioCallStarter(CallSystem.Instance.DialogueStarterWithName("DemoLisovTaskDialogue_starter"));
    // }
    //
    // protected override void DialogueHasExited(DialogueStarter dialogueStarter, ScriptableObject lastNode)
    // {
    //     if (dialogueStarter.DialogueStarterName == "DemoLisovTaskDialogue_starter")
    //     {
    //         StartCoroutine(LevelEndCoroutine());
    //     }
    // }
    //
    private IEnumerator LevelEndCoroutine()
    {
        PlayerScript.Instance.SetFrozenState(FrozenState.Cutscene);
        PlayerScript.Instance.WipeAllTemporaryActions();

        EffectsScript.Instance.FullBlackScreenTransition.PlayWithDuration(2f);

        yield return new WaitForSeconds(1f);

        SceneManager.LoadScene("Scenes/Demo/Checkpoint/Demo Checkpoint");
    }
}
