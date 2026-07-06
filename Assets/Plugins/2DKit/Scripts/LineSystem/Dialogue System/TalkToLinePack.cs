using System.Collections.Generic;
using UnityEngine;
using Kit.Lines;

namespace Kit.Dialogue
{
    [System.Serializable]
    public class TalkToLinePack
    {
        [Header("General fields")]
        [SerializeField]
        private List<LineSet> _oneTimeTalkToLines = new();

        public List<LineSet> OneTimeTalkToLines => _oneTimeTalkToLines;

        [SerializeField]
        private List<LineSet> _generalTalkToLines = new(); // Shuffled every time
        public List<LineSet> GeneralTalkToLines => _generalTalkToLines;

        [SerializeField]
        private DialogueStarter _introductoryDialogueStarter;
        public DialogueStarter IntroductoryDialogueStarter => _introductoryDialogueStarter;

        [SerializeField]
        private DialogueStarter _dialogueStarter;
        public DialogueStarter DialogueStarter => _dialogueStarter;

        [SerializeField]
        private float _timeBetweenSparkDialogueLines = 15f;
        public float TimeBetweenSparkDialogueLines => _timeBetweenSparkDialogueLines;
        [SerializeField]
        private Line[] _sparkDialogueLines;
        public Line[] SparkDialogueLines => _sparkDialogueLines;

        [Header("Custom pipeline fields")]
        [Tooltip("These dialogues can be enabled only through code")]
        [SerializeField]
        private List<DialogueStarter> _otherDialogueStarters = new();

        public List<DialogueStarter> OtherDialogueStarters => _otherDialogueStarters;

        public void SetGeneralTalkToLines(List<LineSet> newGeneralTalkToLines)
        {
            _generalTalkToLines = newGeneralTalkToLines;
        }

        public DialogueStarter GetDialogueStarterWithName(string dialogueStarterName)
        {
            if (_dialogueStarter)
            {
                if (_dialogueStarter.DialogueStarterName == dialogueStarterName)
                {
                    return _dialogueStarter;
                }
            }

            foreach (DialogueStarter otherDialogueStarter in _otherDialogueStarters)
            {
                if (otherDialogueStarter.DialogueStarterName == dialogueStarterName)
                {
                    return otherDialogueStarter;
                }
            }

            return null;
        }

        public DialogueStarter[] GetAllDialogueStarters()
        {
            List<DialogueStarter> dialogueStarters = new List<DialogueStarter>();

            if (_dialogueStarter)
            {
                dialogueStarters.Add(_dialogueStarter);
            }

            dialogueStarters.AddRange(_otherDialogueStarters);

            return dialogueStarters.ToArray();
        }
    }
}
