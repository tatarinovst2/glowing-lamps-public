using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Kit.Controls;
using Kit.Saving;
using Kit.Effects;
using Kit.UI;
using Kit.Interaction;
using UnityEngine.Serialization;

public class HideoutScript : GLKeyInteractableObjectScript, ISaveable
{
    [FormerlySerializedAs("hideoutTag")]
    [Header("Main variables")]
    [SerializeField]
    private int _hideoutTag;
    public int HideoutTag => _hideoutTag;
    public Vector2 movedFromGameObject = new Vector2();

    [SerializeField]
    private AudioSource _audioSource;

    public bool isBeingUsed { get; private set; } = false;
    public HumanoidScript humanoidScriptInside { get; private set; } = null;

    private Animator _animator;
    private Coroutine _playSoundCoroutine;

    protected override void Awake()
    {
        base.Awake();

        _animator = GetComponent<Animator>();
    }

    public void SetHumanoidScriptInside(HumanoidScript humanoidScript)
    {
        if (humanoidScript == null)
        {
            Debug.Log("GetTaken() - error - to clear hideout use Clear() - smth probably went wrong");
        }

        isBeingUsed = true;
        humanoidScriptInside = humanoidScript;
    }

    public override bool IsInteractivityBlocked()
    {
        if (PlayerScript.Instance.PlayerPositionState == PlayerPositionState.InVentilation)
        {
            return true;
        }

        if (isBeingUsed)
        {
            if (PlayerScript.Instance.IsTransportingHumanoid ||
                humanoidScriptInside.HumanoidTag != PlayerScript.Instance.HumanoidTag)
            {
                return true;
            }
        }
        else if (PlayerScript.Instance.PlayerActionState != PlayerActionState.Normal)
        {
            return true;
        }

        return base.IsInteractivityBlocked();
    }

    public override void OnInteractableAreaLeave()
    {
        base.OnInteractableAreaLeave();

        if (isBeingUsed && humanoidScriptInside.HumanoidTag == PlayerScript.Instance.HumanoidTag)
        {
            MainScript.Instance.LeaveHideout(this);
            isBeingUsed = false;
            _animator.Play("Closes");
            _playSoundCoroutine = StartCoroutine(PlaySound());
        }
    }

    protected override void Action(InteractorScript interactorScript)
    {
        base.Action(interactorScript);

        if (PlayerScript.Instance.IsTransportingHumanoid && isBeingUsed == false)
        {
            // Put body in hideout
            
            HumanoidScript humanoidScriptTransported = PlayerScript.Instance.HumanoidScriptBeingTransported;

            PlayerScript.Instance.HumanoidScriptBeingTransported.SetPosition(transform.position.x + movedFromGameObject.x, transform.position.y + movedFromGameObject.y);
            PlayerScript.Instance.HumanoidScriptBeingTransported.RigidBody.velocity = new Vector2(0f, 0f);
            PlayerScript.Instance.DropHumanoid();

            SetHumanoidScriptInside(humanoidScriptTransported);

            if (humanoidScriptTransported is BotScript)
            {
                ((BotScript)humanoidScriptTransported).SetInHideout(true);
            }

            _animator.Play("Closes");
            _playSoundCoroutine = StartCoroutine(PlaySound());
        }
        else
        {
            // Put player in hideout
            
            if (isBeingUsed && humanoidScriptInside.HumanoidTag == PlayerScript.Instance.HumanoidTag)
            {
                MainScript.Instance.LeaveHideout(this);
            }
            else if (isBeingUsed == false && PlayerScript.Instance.PlayerActionState == PlayerActionState.Normal)
            {
                SetHumanoidScriptInside(PlayerScript.Instance);
                PlayerScript.Instance.SetPlayerPositionState(PlayerPositionState.InHideout);
                //Controls.Main.SetTimeToBlockMovement(1f); // TODO
                EffectsScript.Instance.BlackScreenTransition.Play();
            }

            _animator.Play("Closes");
            _playSoundCoroutine = StartCoroutine(PlaySound());
        }
    }

    private IEnumerator PlaySound()
    {
        if (_playSoundCoroutine != null)
        {
            StopCoroutine(_playSoundCoroutine);
        }

        yield return new WaitForSeconds(0.4f);
        _audioSource.Play();
    }

    private void Update()
    {
        if (isBeingUsed && humanoidScriptInside.HumanoidTag == PlayerScript.Instance.HumanoidTag)
        {
            PlayerScript.Instance.SetPosition(transform.position.x + movedFromGameObject.x, transform.position.y + movedFromGameObject.y);
            PlayerScript.Instance.RigidBody.velocity = new Vector2(0f, 0f);

            if (ControlsScript.InGameControls.StickWithName("Movement").West.Hold ||
                ControlsScript.InGameControls.StickWithName("Movement").East.Hold)
            {
                MainScript.Instance.LeaveHideout(this);
                _animator.Play("Closes");
                _playSoundCoroutine = StartCoroutine(PlaySound());
            }
        }
    }

    public void Clear()
    {
        isBeingUsed = false;
        humanoidScriptInside = null;
    }

    public Vector2 Position()
    {
        return transform.position;
    }

    public void Save()
    {
        SaveSystem.SavePrefs.SetBool("Hideout" + _hideoutTag + "IsTaken", isBeingUsed, sceneSensitive: true);

        if (isBeingUsed)
        {
            SaveSystem.SavePrefs.SetInt("Hideout" + _hideoutTag + "HumanoidTag", humanoidScriptInside.HumanoidTag, sceneSensitive: true);
        }
    }

    public void Load()
    {
        bool isTaken = SaveSystem.SavePrefs.GetBool("Hideout" + _hideoutTag + "IsTaken", sceneSensitive: true);

        if (isTaken)
        {
            HumanoidScript humanoidScript = UsefulFunctions.HumanoidScriptWithTag(SaveSystem.SavePrefs.GetInt("Hideout" + _hideoutTag + "HumanoidTag", sceneSensitive: true));
            SetHumanoidScriptInside(humanoidScript);
            
            if (humanoidScript is BotScript)
            {
                ((BotScript)humanoidScript).SetInHideout(true);
            }
        }
    }
}
