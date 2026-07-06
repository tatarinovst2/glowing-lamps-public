using System.Collections.Generic;
using System.Linq;
using Kit.Camera;
using Kit.Controls;
using Kit.Lines;
using Kit.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Kit.Dialogue
{
    public class DialogueHistorySystem : MonoBehaviour
    {
        private static DialogueHistorySystem _instance;
        public static DialogueHistorySystem Instance => _instance;

        public static List<HistoryLinePresenterScript> CurrentHistoryLinePresenterScripts = new();

        [SerializeField]
        private bool _allowDuplicateHistoryLines;
        public bool AllowDuplicateHistoryLines => _allowDuplicateHistoryLines;

        private HistoryLinePresenterScript _chosenHistoryLinePresenterScript;
        public HistoryLinePresenterScript ChosenHistoryLinePresenterScript => _chosenHistoryLinePresenterScript;

        private Dictionary<TalkingScript, List<Line>> _dialogueHistory = new();
        private TalkingScript _lastTalkedScript;

        private void Awake()
        {
            _instance = this;
        }

        private void Start()
        {
            DialogueStarter.OnDialogueExecuteEvent += OnDialogueExecute;
            DialogueLinePresenterScript.OnDialogueLinePresenterConfiguredEvent += OnDialogueLinePresenterConfigured;
            ChooserMenuScript.OnChooserStartedEvent += OnChooserStarted;
            DialogueSystem.OnDialogueDidExitEvent += OnDialogueDidExit;
            DialogueSystem.OnPlayerResponseHasBeenChosenEvent += OnPlayerResponseHasBeenChosen;
        }

        private HistoryLinePresenterScript FindChosenHistoryLinePresenterScript()
        {
            float minDistance = float.PositiveInfinity;
            HistoryLinePresenterScript chosenDialogueScript = null;

            foreach (HistoryLinePresenterScript historyLinePresenterScript in CurrentHistoryLinePresenterScripts)
            {
                foreach (CameraScript cameraScript in CameraScript.All)
                {
                    if (cameraScript.IsScreenPositionInCameraView(ControlsScript.MousePosition()) == false)
                    {
                        continue;
                    }

                    if (IsMouseInsideScrollRect(historyLinePresenterScript.ScrollRect))
                    {
                        return historyLinePresenterScript;
                    }

                    float distance = Mathf.Abs(
                        cameraScript.Camera.WorldToScreenPoint(historyLinePresenterScript.TalkingScript.transform.position).x -
                        ControlsScript.MousePosition().x);

                    if (distance < minDistance)
                    {
                        chosenDialogueScript = historyLinePresenterScript;
                        minDistance = distance;
                    }
                }
            }

            return chosenDialogueScript;
            
            bool IsMouseInsideScrollRect(ScrollRect scrollRect)
            {
                Vector2 localMousePosition;
                RectTransformUtility.ScreenPointToLocalPointInRectangle(scrollRect.GetComponent<RectTransform>(), 
                    ControlsScript.MousePosition(), null, out localMousePosition);

                return scrollRect.GetComponent<RectTransform>().rect.Contains(localMousePosition);
            }
        }

        private void OnDialogueExecute(DialogueStarter dialogueStarter, DialogueableNpcScript dialogueableNpcScript)
        {
            _dialogueHistory[dialogueableNpcScript] = new List<Line>();
        }

        private void OnDialogueLinePresenterConfigured(DialogueLinePresenterScript dialogueLinePresenterScript)
        {
            if (_dialogueHistory.ContainsKey(dialogueLinePresenterScript.TalkingScript) == false)
            {
                _dialogueHistory[dialogueLinePresenterScript.TalkingScript] = new List<Line>();
            }

            _dialogueHistory[dialogueLinePresenterScript.TalkingScript].Add(dialogueLinePresenterScript.LineToShow);

            _lastTalkedScript = dialogueLinePresenterScript.TalkingScript;
        }

        private void OnChooserStarted()
        {
            // Spawn History Line Presenters for each TalkingScript that is in dialogueHistory

            foreach (TalkingScript talkingScript in _dialogueHistory.Keys)
            {
                if (talkingScript is CallerNpcScript)
                {
                    GameObject callerHistoryPresenter = UICanvasScript.CreateElement("UI/Presenters/Caller History Line Presenter");

                    HistoryLinePresenterScript callerHistoryLinePresenterScript = callerHistoryPresenter.GetComponent<HistoryLinePresenterScript>();
                    callerHistoryLinePresenterScript.Configure(_dialogueHistory[talkingScript], talkingScript);
                    continue;
                }

                GameObject historyPresenter = UICanvasScript.CreateElement("UI/Presenters/History Line Presenter");

                HistoryLinePresenterScript historyLinePresenterScript = historyPresenter.GetComponent<HistoryLinePresenterScript>();
                historyLinePresenterScript.Configure(_dialogueHistory[talkingScript], talkingScript);
            }
        }

        private void OnPlayerResponseHasBeenChosen(PlayerResponse playerResponse)
        {
            for (int i = CurrentHistoryLinePresenterScripts.Count - 1; i >= 0; i--)
            {
                HistoryLinePresenterScript historyLinePresenterScript = CurrentHistoryLinePresenterScripts[i];

                CurrentHistoryLinePresenterScripts.RemoveAt(i);
                Destroy(historyLinePresenterScript.gameObject);
            }
        }

        private void OnDialogueDidExit(DialogueStarter dialogueStarter, ScriptableObject lastNode, bool force = false)
        {
            _dialogueHistory.Clear();
        }

        private void OnDestroy()
        {
            _instance = null;

            DialogueStarter.OnDialogueExecuteEvent -= OnDialogueExecute;
            DialogueLinePresenterScript.OnDialogueLinePresenterConfiguredEvent -= OnDialogueLinePresenterConfigured;
            ChooserMenuScript.OnChooserStartedEvent -= OnChooserStarted;
            DialogueSystem.OnDialogueDidExitEvent -= OnDialogueDidExit;
            DialogueSystem.OnPlayerResponseHasBeenChosenEvent -= OnPlayerResponseHasBeenChosen;
        }

        private void UpdateHistory()
        {
            if (CurrentHistoryLinePresenterScripts.Count == 0)
            {
                return;
            }

            // 

            if ((ControllerLayoutScript.ControllerLayout == ControllerLayout.KeyboardAndMouse)
                && (ControlsScript.UIControls.StickWithName("Camera").Vector2 != new Vector2()))
            {
                _chosenHistoryLinePresenterScript = FindChosenHistoryLinePresenterScript();
            }
            else
            {
                if (_chosenHistoryLinePresenterScript == null)
                {
                    if (_lastTalkedScript != null)
                    {
                        _chosenHistoryLinePresenterScript = CurrentHistoryLinePresenterScripts.Find(
                            x => x.TalkingScript == _lastTalkedScript);
                    }
                    else
                    {
                        _chosenHistoryLinePresenterScript = CurrentHistoryLinePresenterScripts[0];
                    }
                }
            }

            // Gamepad controls

            List<HistoryLinePresenterScript> sortedDialoguePresenterScripts = CurrentHistoryLinePresenterScripts.OrderBy(
                x => x.TalkingScript.transform.position.x).ToList();

            int chosenIndex = sortedDialoguePresenterScripts.IndexOf(_chosenHistoryLinePresenterScript);

            if (ControllerLayoutScript.ControllerLayout == ControllerLayout.KeyboardAndMouse)
            {
                if (ControlsScript.UIControls.StickWithName("Movement").East.Down ||
                    ControlsScript.UIControls.StickWithName("Movement 2").East.Down)
                {
                    if (chosenIndex + 1 >= CurrentHistoryLinePresenterScripts.Count)
                    {
                        _chosenHistoryLinePresenterScript = sortedDialoguePresenterScripts[0];
                    }
                    else
                    {
                        _chosenHistoryLinePresenterScript = sortedDialoguePresenterScripts[chosenIndex + 1];
                    }
                }
                else if (ControlsScript.UIControls.StickWithName("Movement").West.Down ||
                         ControlsScript.UIControls.StickWithName("Movement 2").West.Down)
                {
                    if (chosenIndex == 0)
                    {
                        _chosenHistoryLinePresenterScript =
                            sortedDialoguePresenterScripts[CurrentHistoryLinePresenterScripts.Count - 1];
                    }
                    else
                    {
                        _chosenHistoryLinePresenterScript = sortedDialoguePresenterScripts[chosenIndex - 1];
                    }
                }
            }
            else
            {
                if (ControlsScript.UIControls.StickWithName("Camera").East.Down)
                {
                    if (chosenIndex + 1 >= CurrentHistoryLinePresenterScripts.Count)
                    {
                        _chosenHistoryLinePresenterScript = sortedDialoguePresenterScripts[0];
                    }
                    else
                    {
                        _chosenHistoryLinePresenterScript = sortedDialoguePresenterScripts[chosenIndex + 1];
                    }
                }
                else if (ControlsScript.UIControls.StickWithName("Camera").West.Down)
                {
                    if (chosenIndex == 0)
                    {
                        _chosenHistoryLinePresenterScript =
                            sortedDialoguePresenterScripts[CurrentHistoryLinePresenterScripts.Count - 1];
                    }
                    else
                    {
                        _chosenHistoryLinePresenterScript = sortedDialoguePresenterScripts[chosenIndex - 1];
                    }
                }

                if (_chosenHistoryLinePresenterScript.Scrollable == false)
                {
                    return;
                }

                float contentHeight = _chosenHistoryLinePresenterScript.ScrollRect.content.sizeDelta.y;
                float scrollSpeed = 5f;

                if (ControlsScript.UIControls.StickWithName("Camera").North.Hold)
                {
                    _chosenHistoryLinePresenterScript.ScrollRect.verticalNormalizedPosition +=
                        (scrollSpeed * Time.deltaTime) / (contentHeight / 100f);
                }
                else if (ControlsScript.UIControls.StickWithName("Camera").South.Hold)
                {
                    _chosenHistoryLinePresenterScript.ScrollRect.verticalNormalizedPosition -=
                        (scrollSpeed * Time.deltaTime) / (contentHeight / 100f);
                }
            }
        }

        private void Update()
        {
            if (DialogueSystem.Instance.ShowDialogueHistory)
            {
                UpdateHistory();
            }
        }
    }
}