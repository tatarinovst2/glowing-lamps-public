using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;
using Kit.UI.Commands;
using TMPro;

namespace Kit.UI
{
    public class UIConsoleScript : MonoBehaviour
    {
        private static UIConsoleScript _instance;
        public static UIConsoleScript Instance => _instance;

        [SerializeField]
        private TMP_InputField _inputField;
        [SerializeField]
        private TextMeshProUGUI _outputText;
        [SerializeField]
        private ConsoleHistory _consoleHistory;
        [SerializeField]
        private RectTransform _contentRectTransform;

        [SerializeField]
        private List<UIConsoleCommand> _uiConsoleCommands = new();
        public List<UIConsoleCommand> UIConsoleCommands => _uiConsoleCommands;

        public delegate void OnConsoleQuit();
        public static OnConsoleQuit OnConsoleQuitEvent;

        private void Awake()
        {
            _instance = this;
        }

        private void Start()
        {
            OutputToConsole("help", true);
            OutputToConsole(GetHelpString());
        }

        private void OnDestroy()
        {
            _instance = null;
        }

        protected void OutputToConsole(string thisString, bool isCommand = false)
        {
            StringBuilder stringBuilder = new StringBuilder();

            stringBuilder.Append(_outputText.text.TrimEnd());
            stringBuilder.AppendLine();

            if (isCommand == false)
            {
                stringBuilder.AppendLine(thisString);
            }
            else
            {
                stringBuilder.AppendLine($"<color=yellow>{thisString}</color>");
            }

            _outputText.text = stringBuilder.ToString();
        }

        public string GetHelpString()
        {
            StringBuilder stringBuilder = new StringBuilder();

            stringBuilder.AppendLine("Available commands: ");

            foreach (UIConsoleCommand uiConsoleCommand in _uiConsoleCommands)
            {
                stringBuilder.AppendLine(uiConsoleCommand.GetQuickInfo());
            }

            return stringBuilder.ToString();
        }

        private void ActionBasedOnText()
        {
            string inputString = _inputField.text.ToLower().Trim();

            if (inputString == "")
            {
                Debug.Log("Input string is empty");
                return;
            }

            _consoleHistory.Add(inputString);

            List<string> parameters = new();

            int startIndex = 0;
            bool inQuotes = false;

            for (int i = 0; i < inputString.Length; i++)
            {
                if (inputString[i] == '"')
                {
                    inQuotes = !inQuotes;
                }
                else if (!inQuotes && inputString[i] == ' ')
                {
                    string word = inputString.Substring(startIndex, i - startIndex);

                    parameters.Add(word);

                    startIndex = i + 1;
                }
            }

            string lastWord = inputString.Substring(startIndex).Trim();

            parameters.Add(lastWord);

            for (int i = 0; i < parameters.Count; i++)
            {
                if (parameters[i].StartsWith('"') && parameters[i].EndsWith('"'))
                {
                    parameters[i] = parameters[i].Substring(1, parameters[i].Length - 2);
                }
            }

            OutputToConsole(_inputField.text, true);
            Action(parameters.ToArray());

            _currentHistoryIndex = -1;
        }

        protected virtual void Action(string[] parameters)
        {
            string[] parametersWithoutAction = parameters[1..];

            foreach (UIConsoleCommand uiConsoleCommand in _uiConsoleCommands)
            {
                if (string.Equals(uiConsoleCommand.GetName(), parameters[0], StringComparison.CurrentCultureIgnoreCase))
                {
                    OutputToConsole(uiConsoleCommand.Action(parametersWithoutAction));
                    return;
                }
            }

            OutputToConsole("No such command. Try 'help' to see available commands.");
        }

        private int _currentHistoryIndex = -1;
        private string _nonHistoryText = "";

        private void UpdateShowingHistory()
        {
            if (_consoleHistory == null)
            {
                Debug.Log("Console history is null. You might want to add ConsoleHistory to the console");
                return;
            }

            if (Keyboard.current == null)
            {
                return;
            }

            if (Keyboard.current.upArrowKey.wasPressedThisFrame)
            {
                if (_currentHistoryIndex == -1)
                {
                    _nonHistoryText = _inputField.text;
                }

                if (_consoleHistory.History.Count == 0)
                {
                    return;
                }

                _currentHistoryIndex++;

                if (_currentHistoryIndex > _consoleHistory.History.Count - 1)
                {
                    _currentHistoryIndex = -1;
                }

                _inputField.text = _consoleHistory.GetFromLast(_currentHistoryIndex);
                _inputField.MoveToEndOfLine(false, false);
            }
            else if (Keyboard.current.downArrowKey.wasPressedThisFrame)
            {
                if (_currentHistoryIndex == -1)
                {
                    return;
                }

                _currentHistoryIndex--;

                if (_currentHistoryIndex == -1)
                {
                    _inputField.text = _nonHistoryText;
                    return;
                }

                _inputField.text = _consoleHistory.GetFromLast(_currentHistoryIndex);
                _inputField.MoveToEndOfLine(false, false);
            }
        }

        private void UpdateContentSize()
        {
            if (_contentRectTransform != null && _outputText != null)
            {
                _contentRectTransform.sizeDelta =
                    new Vector2(_contentRectTransform.sizeDelta.x, _outputText.preferredHeight);
            }
        }

        public void Quit()
        {
            gameObject.SetActive(false);
            OnConsoleQuitEvent?.Invoke();
        }

        private void Update()
        {
            if (Keyboard.current == null)
            {
                Debug.Log("Keyboard is null");
                return;
            }

            if (_inputField.text.Contains("=")) // Prevents the equals key from being written after the console is opened
            {
                _inputField.text = _inputField.text.Replace("=", "");
            }

            _inputField.Select();
            _inputField.ActivateInputField();

            UpdateShowingHistory();

            if (Keyboard.current.equalsKey.wasPressedThisFrame)
            {
                Quit();
            }

            if (Keyboard.current.enterKey.wasPressedThisFrame)
            {
                ActionBasedOnText();
            }

            UpdateContentSize();
        }
    }
}
