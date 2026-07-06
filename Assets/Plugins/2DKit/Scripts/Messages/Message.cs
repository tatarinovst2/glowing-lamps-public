using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Kit.Localization;
using UnityEngine.Serialization;

namespace Kit.Messages
{
    [System.Serializable]
    [CreateAssetMenu(menuName = "Kit/Messages/Message")]
    public class Message : ScriptableObject, ILocalizable
    {
        [SerializeField]
        private TextData _textData;
        public TextData TextData => _textData;

        [FormerlySerializedAs("_messageItemName")]
        [SerializeField]
        [FormerlySerializedAs("messageName")]
        private string _messageName;
        public string MessageName => _messageName;

        public string LocalizableName => _messageName;

        public void Localize(TextData textData)
        {
            _textData = textData;
        }

        public void Localize(Localize localizedLine)
        {
            _textData = localizedLine.TextData;
        }

        public void Show(TextData endTextData = null)
        {
            if (MessageSystem.Instance == null)
            {
                Debug.LogError("MessageSystem is null. Make sure you have MessageSystem prefab in your scene");
                return;
            }

            MessageSystem.Instance.ShowMessage(this, endTextData: endTextData);
        }
    }
}
