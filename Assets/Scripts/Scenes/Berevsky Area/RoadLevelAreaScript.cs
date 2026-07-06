using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Kit.Debugging;
using Kit.Camera;
using Kit.Dialogue;
using Kit.Lines;
using Kit.Effects;
using Kit.Items;
using Kit.Saving;
using UnityEngine.Serialization;

public class RoadLevelAreaScript : LevelAreaScript, ISaveable
{
    [FormerlySerializedAs("_testCarScript")]
    [SerializeField]
    private CarScript _carScript;
    [FormerlySerializedAs("_testCarInCarWash")]
    [SerializeField]
    private CarScript _carInCarWash;

    private bool _talkedToLisov;
    private bool _usedTheCar;

    protected override void Start()
    {
        base.Start();

        if (_talkedToLisov == false)
        {
            UsefulFunctions.TriggerInteractableWithName("players_car_opening").enabled = false;
        }
    }

    public override void WillNotLoadSave()
    {
        PlayerScript.Instance.AddTemporaryActionLast(new Action(ActionState.Custom, PlayerScript.Instance.gameObject.transform.position, 99999f, Direction.Right, "", true, "Custom_Smoking", ActionState.Standing));
        Invoke("ActivateLisovOpeningCall", 5f);

        CameraScript.Main.SetDesiredCameraPosition(new Vector2(PlayerScript.Instance.gameObject.transform.position.x, PlayerScript.Instance.Position().y + 1f));
        PlayerScript.Instance.SetFrozenState(FrozenState.Cutscene);

        NotebookSystem.Instance.NoteWithName("BerevskyArea_Goal_General_note")?.Use();
    }

    private void ActivateLisovOpeningCall()
    {   
        //if (dialogueStarter.dialogueStarterName == "lisov_opening_call")
        //{
            PlayerScript.Instance.WipeAllTemporaryActions();
        //}

        PlayerScript.Instance.SetFrozenState(FrozenState.None);
        PlayerScript.Instance.WalkieTalkieScript.Activate("lisov_opening_call");
    }

    public override void LineHasBeenReceived(Line line, TalkingScript talkingScript)
    {
        if (line.LineName == "lisov_opening_main_8")
        {
            NotebookSystem.Instance.NoteWithName("BerevskyArea_Fact_lisov_car_wash_note")?.Use();
        }
        else if (line.LineName is "lisov_opening_brief_3" or "lisov_opening_main_6")
        {
            ItemSystem.Instance.TryAddItem(ItemType.Money, 150);
        }
    }

    protected override void DialogueWillExecute(DialogueStarter dialogueStarter, DialogueableNpcScript dialogueableNpcScript)
    {
        base.DialogueWillExecute(dialogueStarter, dialogueableNpcScript);

        if (dialogueStarter.DialogueStarterName == "lisov_opening_call")
        {
            UsefulFunctions.TriggerInteractableWithName("players_car_opening").enabled = true;
        }
    }

    public override void TriggerKeyHasFired(TriggerKeyInteractableScript triggerKeyInteractableScript)
    {
        if (triggerKeyInteractableScript.TriggerName == "players_car_opening")
        {
            StartCoroutine(StartedTheCar());
        }
    }

    private IEnumerator StartedTheCar()
    {
        PlayerScript.Instance.SetFrozenState(FrozenState.Cutscene);
        _usedTheCar = true;
        // EffectsScript.Instance.BlackScreenTransition.Play();

        _carScript.AddHumanoid(PlayerScript.Instance, HumanoidInCarState.Driver, new Vector2(0.366667f, 0.13333f));
        _carScript.CycleDoor(0);

        yield return new WaitForSeconds(1f);

        _carScript.StartUp();

        yield return new WaitForSeconds(3f);

        _carScript.MoveTo(new Vector2(-30f, 100f), 10f, 2f);

        yield return new WaitForSeconds(2f);

        //

        PlayerScript.Instance.SetPlayerPositionState(PlayerPositionState.Normal);
        PlayerScript.Instance.Teleport(new Vector2(-2.5f, 0.85f), false, false);
        EffectsScript.Instance.BlackScreenTransition.Play();
        PlayerScript.Instance.SetFrozenState(FrozenState.None);
        _carScript.RemoveHumanoid(PlayerScript.Instance);

        _carInCarWash.CycleDoors();
    }

    public void Save()
    {
        SaveSystem.SavePrefs.SetBool("RoadLevelAreaTalkedToLisov", _talkedToLisov, sceneSensitive: true);
        SaveSystem.SavePrefs.SetBool("RoadLevelAreaUsedTheCar", _usedTheCar, sceneSensitive: true);
    }

    public void Load()
    {
        _talkedToLisov = SaveSystem.SavePrefs.GetBool("RoadLevelAreaTalkedToLisov", false, sceneSensitive: true);
        _usedTheCar = SaveSystem.SavePrefs.GetBool("RoadLevelAreaUsedTheCar", false, sceneSensitive: true);
    }
}
