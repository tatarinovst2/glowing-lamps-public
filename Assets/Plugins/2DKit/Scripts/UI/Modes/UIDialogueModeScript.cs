using Kit.Dialogue;
using UnityEngine;

namespace Kit.UI
{
    public class UIDialogueModeScript : UIModeScript
    {
        private void Awake()
        {
            DialogueStarter.OnDialogueExecuteEvent += OnDialogueExecute;
            DialogueSystem.OnDialogueWillExitEvent += OnDialogueWillExit;
        }

        private void OnDialogueExecute(DialogueStarter dialogueStarter, DialogueableNpcScript dialogueableNpcScript)
        {
            UIScript.Instance.ActivateUIMode(this);
        }

        private void OnDialogueWillExit(DialogueStarter dialogueStarter, ScriptableObject lastNode, bool force = false)
        {
            UIScript.Instance.DeactivateUIMode(this);
        }

        public override void OnActivate()
        {
            
        }

        public override void OnDeactivate()
        {

        }

        public override void OnCache()
        {
            if (ChooserMenuScript.Current)
            {
                ChooserMenuScript.Current.enabled = false;
            }
        }

        public override void OnUseCached()
        {
            if (ChooserMenuScript.Current)
            {
                ChooserMenuScript.Current.enabled = true;
            }
        }

        private void OnDestroy()
        {
            DialogueStarter.OnDialogueExecuteEvent -= OnDialogueExecute;
            DialogueSystem.OnDialogueWillExitEvent -= OnDialogueWillExit;
        }
    }
}