using System;
using UnityEngine;
using Kit.Dialogue;

namespace Kit.Camera
{
    public class DialogueCameraModeScript : CameraModeScript
    {
        private Vector2 _inDialogueCameraPosition;

        [SerializeField]
        private Vector2 _inDialogueOffset = new(0f, 1f);

        private void Awake()
        {
            DialogueStarter.OnDialogueExecuteEvent += OnDialogueExecute;
            DialogueSystem.OnDialogueWillExitEvent += OnDialogueWillExit;
        }

        private void OnDialogueExecute(DialogueStarter dialogueStarter, DialogueableNpcScript dialogueableNpcScript)
        {
            CameraScript.SetCameraMode(this);
        }

        private void OnDialogueWillExit(DialogueStarter dialogueStarter, ScriptableObject lastNode, bool force = false)
        {
            TryExitCameraMode();
        }

        private void OnDestroy()
        {
            DialogueStarter.OnDialogueExecuteEvent -= OnDialogueExecute;
            DialogueSystem.OnDialogueWillExitEvent -= OnDialogueWillExit;
        }

        public override void Run()
        {
            Vector2 playerPosition = PlayerDialogueableScript.Instance.transform.position;

            if (CallerNpcScript.Instance != null && CallerNpcScript.Instance.InDialogue &&
                DialogueSystem.Instance.CustomScriptingEnabled == false)
            {
                _inDialogueCameraPosition = new Vector2((playerPosition.x + playerPosition.x) / 2f, playerPosition.y + 1f);
            }
            else if (DialogueSystem.Instance.MainDialogueableNpcScriptInDialogue != null)
            {
                if (DialogueSystem.Instance.AutoCamera)
                {
                    Vector2 currentBotScriptInDialoguePosition =
                        DialogueSystem.Instance.MainDialogueableNpcScriptInDialogue.Position();

                    _inDialogueCameraPosition = new Vector2(
                        (playerPosition.x + currentBotScriptInDialoguePosition.x) / 2f, 
                        (playerPosition.y + currentBotScriptInDialoguePosition.y) / 2f) + _inDialogueOffset;
                }
                else
                {
                    if (DialogueSystem.Instance.CustomCameraPosition != new Vector2())
                    {
                        _inDialogueCameraPosition = DialogueSystem.Instance.CustomCameraPosition;
                    }
                    else
                    {
                        Debug.Log("Error - no customCameraPosition set");
                    }
                }
            }

            if (_inDialogueCameraPosition != new Vector2())
            {
                CameraScript.SetDesiredCameraPosition(_inDialogueCameraPosition);
            }
        }
    }
}