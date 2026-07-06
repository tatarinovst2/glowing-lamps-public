using System;
using System.Collections.Generic;
using Kit.Localization;
using UnityEngine;
using Kit.UI;

namespace Kit.Messages
{
    [DefaultExecutionOrder(-50)]
    public class MessageSystem : MonoBehaviour
    {
        private static MessageSystem _instance;
        public static MessageSystem Instance => _instance;

        [SerializeField]
        private MessagesConfig _messagesConfig;
        public MessagesConfig MessagesConfig => _messagesConfig;

        private Dictionary<string, Message> _messages;

        private void Awake()
        {
            _instance = this;
        }

        private void Start()
        {
            InitializeMessages();
        }

        private void OnDestroy()
        {
            _instance = null;
        }

        private void InitializeMessages()
        {
            _messages = new Dictionary<string, Message>();

            foreach (var message in _messagesConfig.Messages)
            {
                _messages.Add(message.MessageName, message);
            }
        }

        public Message GetMessage(string messageName)
        {
            if (_messages.TryGetValue(messageName, out var message))
            {
                return message;
            }

            Debug.LogError($"Message with name {messageName} not found");
            return null;
        }

        public void ShowMessage(Message message, TextData endTextData = null, float duration = 2f)
        {
            if (message == null)
            {
                Debug.LogError("Message is null");
                return;
            }

            if (UIMessagePresenterControllerScript.Instance == null)
            {
                Debug.LogError("UIMessagePresenterControllerScript is null. Make sure you have UIMessagePresenterController prefab in your scene");
                return;
            }

            UIMessagePresenterControllerScript.Instance.ShowMessage(message, endTextData: endTextData, timeToShow: duration);
        }

        public void ShowMessage(TextData textData, TextData endTextData = null, float duration = 2f)
        {
            if (UIMessagePresenterControllerScript.Instance == null)
            {
                Debug.LogError("UIMessagePresenterControllerScript is null. Make sure you have UIMessagePresenterController prefab in your scene");
                return;
            }

            UIMessagePresenterControllerScript.Instance.ShowMessage(textData, endTextData: endTextData, timeToShow: duration);
        }

        public void ShowMessage(string messageString, float duration = 2f)
        {
            if (UIMessagePresenterControllerScript.Instance == null)
            {
                Debug.LogError("UIMessagePresenterControllerScript is null. Make sure you have UIMessagePresenterController prefab in your scene");
                return;
            }

            UIMessagePresenterControllerScript.Instance.ShowMessage(messageString, timeToShow: duration);
        }
    }
}
