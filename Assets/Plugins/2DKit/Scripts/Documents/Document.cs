using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Kit.Localization;
using UnityEngine.Serialization;

namespace Kit.Documents
{
    [Serializable]
    public class Illustration
    {
        [SerializeField]
        private Sprite _sprite;
        public Sprite Sprite => _sprite;

        [SerializeField]
        private int _page;
        public int Page => _page;
    }

    [Serializable]
    [CreateAssetMenu(menuName="Kit/Documents/Document")]
    public class Document : ScriptableObject, ILocalizable
    {
        [FormerlySerializedAs("labelTextData")]
        [SerializeField]
        private TextData _labelTextData;
        public TextData LabelTextData => _labelTextData;

        [FormerlySerializedAs("textData")]
        [SerializeField]
        private TextData _textData;
        public TextData TextData => _textData;

        [SerializeField]
        private List<Illustration> _illustrations;
        public List<Illustration> Illustrations => _illustrations;

        [FormerlySerializedAs("_documentItemName")]
        [FormerlySerializedAs("documentName")]
        [SerializeField]
        private string _documentName;
        public string DocumentName => _documentName;

        public string LocalizableName => _documentName;

        public void Localize(Localize localizedLine)
        {
            bool containsLabel = false;

            foreach (LocalizedText localizedText in localizedLine.TextData.LocalizedTexts)
            {
                if (localizedText.Text.Contains("Label: "))
                {
                    containsLabel = true;
                    break;
                }
            }

            if (containsLabel)
            {
                List<LocalizedText> localizedLabels = new List<LocalizedText>();

                foreach (LocalizedText localizedText in localizedLine.TextData.LocalizedTexts)
                {
                    string text = localizedText.Text.Replace("Label: ", "");
                    text = text.Split('\n')[0];
                    
                    localizedLabels.Add(new LocalizedText(localizedText.Language, text));
                }

                _labelTextData = new TextData(localizedLabels.ToArray());

                List<LocalizedText> localizedTexts = new List<LocalizedText>();

                foreach (LocalizedText localizedText in localizedLine.TextData.LocalizedTexts)
                {
                    List<string> textLines = new List<string>(localizedText.Text.Split('\n'));
                    textLines.RemoveAt(0);

                    localizedTexts.Add(new LocalizedText(localizedText.Language, String.Join('\n', textLines)));
                }

                _textData = new TextData(localizedTexts.ToArray());
            }
            else
            {
                Debug.LogError("Document " + _documentName + " is missing a label!");
                _textData = localizedLine.TextData;
            }
        }
    }
}
