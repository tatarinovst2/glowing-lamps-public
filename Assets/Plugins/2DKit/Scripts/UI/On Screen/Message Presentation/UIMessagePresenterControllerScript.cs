using System;
using UnityEngine;
using Kit.Localization;
using Kit.UI;
using Kit.Messages;

namespace Kit.UI
{
    public class UIMessagePresenterControllerScript : UIPresenterController<UIMessagePresenterScript>
    {
        private static UIMessagePresenterControllerScript _instance;
        public static UIMessagePresenterControllerScript Instance => _instance;

        protected override void Awake()
        {
            _instance = this;

            base.Awake();
        }

        public void ShowMessage(Message message,
            UIMessageColorScheme uiMessageColorScheme = UIMessageColorScheme.Default, float timeToShow = 2f, TextData endTextData = null)
        {
            if (message == null)
            {
                Debug.LogError("Message is null");
                return;
            }

            if (endTextData != null)
            {
                ShowMessage(message.TextData.FormatEnd(endTextData), uiMessageColorScheme, timeToShow);
                return;
            }

            ShowMessage(message.TextData, uiMessageColorScheme, timeToShow);
        }

        public void ShowMessage(string message,
            UIMessageColorScheme uiMessageColorScheme = UIMessageColorScheme.Default, float timeToShow = 2f)
        {
            if (string.IsNullOrEmpty(message))
            {
                Debug.LogError("Message is null or empty");
                return;
            }

            ShowMessage(new TextData(message), uiMessageColorScheme, timeToShow);
        }

        public void ShowMessage(TextData textData,
            UIMessageColorScheme uiMessageColorScheme = UIMessageColorScheme.Default, float timeToShow = 2f, TextData endTextData = null)
        {
            if (textData == null)
            {
                Debug.LogError("TextData is null");
                return;
            }

            foreach (var messagePresenterScript in Presenters)
            {
                if (messagePresenterScript.TextData == textData)
                {
                    return;
                }
            }

            GameObject messageObject = UICanvasScript.CreateElement("UI/Presenters/Message Presenter");

            UIMessagePresenterScript uiMessagePresenterScript = messageObject.GetComponent<UIMessagePresenterScript>();

            if (endTextData != null)
            {
                uiMessagePresenterScript.SetTextData(textData.FormatEnd(endTextData));
            }
            else
            {
                uiMessagePresenterScript.SetTextData(textData);
            }

            uiMessagePresenterScript.SetColorScheme(uiMessageColorScheme);

            UIFromStackRemovalScript uiFromStackRemovalScript = messageObject.GetComponent<UIFromStackRemovalScript>();

            if (uiFromStackRemovalScript)
            {
                uiFromStackRemovalScript.SetTimeToShow(timeToShow);
            }

            AddPresenter(uiMessagePresenterScript);
        }

        private void OnDestroy()
        {
            _instance = null;
        }
    }
}