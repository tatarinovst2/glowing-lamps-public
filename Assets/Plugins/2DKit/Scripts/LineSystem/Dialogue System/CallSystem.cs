using System;
using System.Collections.Generic;
using Kit.Localization;
using UnityEngine;
using Kit.Saving;
using Kit.Lines;

namespace Kit.Dialogue
{
    [Serializable]
    public class CallerData
    {
        [SerializeField] private TextData _nameData;
        public TextData NameData => _nameData;

        [SerializeField] private Sprite _photoSprite;
        public Sprite PhotoSprite => _photoSprite;

        [SerializeField] private NpcResponse[] _npcResponses;
        public NpcResponse[] NpcResponses => _npcResponses;

        [SerializeField] private DialogueStarter[] _dialogueStarters;
        public DialogueStarter[] DialogueStarters => _dialogueStarters;
    }

    public class CallSystem : MonoBehaviour, ISaveable
    {
        private static CallSystem _instance;
        public static CallSystem Instance => _instance;

        [SerializeField] private List<DialogueStarter> _radioCallStarters = new();

        [SerializeField] private CallerData[] _callerData;

        private void Awake()
        {
            _instance = this;
        }

        public CallerData CallerDataForLine(Line line)
        {
            foreach (CallerData callerData in _callerData)
            {
                foreach (NpcResponse npcResponse in callerData.NpcResponses)
                {
                    foreach (Line npcLine in npcResponse.Lines)
                    {
                        if (npcLine == line)
                        {
                            return callerData;
                        }
                    }
                }

                foreach (DialogueStarter dialogueStarter in callerData.DialogueStarters)
                {
                    Line[] npcLinesInDialogueStarters = dialogueStarter.GetLinesInDialogue(GetLinesMode.OnlyNpc);

                    foreach (Line npcLine in npcLinesInDialogueStarters)
                    {
                        if (npcLine == line)
                        {
                            return callerData;
                        }
                    }
                }
            }

            return null;
        }

        public DialogueStarter DialogueStarterWithName(string dialogueStarterName)
        {
            foreach (DialogueStarter radioCallStarter in _radioCallStarters)
            {
                if (radioCallStarter.DialogueStarterName == dialogueStarterName)
                {
                    return radioCallStarter;
                }
            }

            return null;
        }

        public void ExecuteRadioCallStarter(string dialogueStarterName)
        {
            DialogueStarter dialogueStarter = DialogueStarterWithName(dialogueStarterName);

            if (dialogueStarter == null)
            {
                Debug.LogError("There is no DialogueStarter in radioCallStarters with name: " + dialogueStarterName);
                return;
            }

            ExecuteRadioCallStarter(dialogueStarter);
        }

        public static void ExecuteRadioCallStarter(DialogueStarter dialogueStarter)
        {
            if (CallerNpcScript.Instance == null)
            {
                Debug.LogError("There is no CallerScript in the scene");
                return;
            }

            dialogueStarter.Execute(CallerNpcScript.Instance);
        }

        private void OnDestroy()
        {
            _instance = null;
        }

        public void NoLoad()
        {
            foreach (DialogueStarter radioCallStarter in _radioCallStarters)
            {
                radioCallStarter.NoLoad();
            }
        }

        public void Save()
        {
            foreach (DialogueStarter radioCallStarter in _radioCallStarters)
            {
                radioCallStarter.Save();
            }
        }

        public void Load()
        {
            foreach (DialogueStarter radioCallStarter in _radioCallStarters)
            {
                radioCallStarter.Load();
            }
        }
    }
}