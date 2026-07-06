using UnityEngine;
using Kit.UI;

namespace Kit.Dialogue
{
    public class CallerNpcScript : DialogueableNpcScript
    {
        private static CallerNpcScript _instance;
        public static CallerNpcScript Instance => _instance;

        private Vector2 _initialLocalPosition;

        protected override void Awake()
        {
            base.Awake();

            _instance = this;
            _initialLocalPosition = transform.localPosition;

            DialogueSystem.OnDialogueWillExitEvent += OnDialogueWillExit;

            gameObject.SetActive(false);
        }

        private void OnEnable()
        {
            SetIsFlipped();
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            _instance = null;

            DialogueSystem.OnDialogueWillExitEvent -= OnDialogueWillExit;
        }

        private void OnDialogueWillExit(DialogueStarter dialogueStarter, ScriptableObject lastNode, bool force = false)
        {
            if (DialogueSystem.Instance.MainDialogueableNpcScriptInDialogue == this)
            {
                Hide();
            }
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }

        protected override GameObject CreateLinePresenter(bool forDialogue = false)
        {
            return UICanvasScript.CreateElement("UI/Presenters/Caller Line Presenter");
        }

        private void SetIsFlipped()
        {
            if (PlayerDialogueableScript.Instance.IsFlipped() == false)
            {
                transform.localPosition = _initialLocalPosition;
            }
            else
            {
                transform.localPosition = new Vector2(-_initialLocalPosition.x, _initialLocalPosition.y);
            }
        }
    }
}