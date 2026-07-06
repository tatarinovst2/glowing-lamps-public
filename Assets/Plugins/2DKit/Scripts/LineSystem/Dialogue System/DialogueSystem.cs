using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Kit.Dialogue
{
    public enum DialoguePresenterSkipType
    {
        Instant,
        TimeScaleSpeedUp
    }

    public class DialogueSystem : MonoBehaviour
    {
        private static DialogueSystem _instance;
        public static DialogueSystem Instance => _instance;

        private bool _inDialogue;
        public bool InDialogue => _inDialogue;

        private DialogueStarter _currentDialogueStarter;
        public DialogueStarter CurrentDialogueStarter => _currentDialogueStarter;

        [SerializeField]
        private bool _showDialogueHistory;
        public bool ShowDialogueHistory => _showDialogueHistory;

        [SerializeField]
        private DialoguePresenterSkipType _dialoguePresenterSkipType = DialoguePresenterSkipType.Instant;
        public DialoguePresenterSkipType DialoguePresenterSkipType => _dialoguePresenterSkipType;

        [SerializeField]
        private LayerMask _playerDialogueableVisibleLayerMask;
        public LayerMask PlayerDialogueableVisibleLayerMask => _playerDialogueableVisibleLayerMask;

        public static List<DialogueLinePresenterScript> CurrentDialoguePresenterScripts = new();

        private Dictionary<string, DialogueStarter> _dialogueStarters = new();

        private void Awake()
        {
            _instance = this;
        }

        private void Start()
        {
            DialogueStarter.OnDialogueExecuteEvent += OnDialogueExecute;
            DialogueLinePresenterScript.OnDialogueLinePresenterConfiguredEvent += OnDialogueLinePresenterConfigured;

            CacheDialogueStarters();
        }

        private DialogueableNpcScript _mainDialogueableNpcScriptInDialogue;
        public DialogueableNpcScript MainDialogueableNpcScriptInDialogue => _mainDialogueableNpcScriptInDialogue;

        private List<DialogueableNpcScript> _additionalDialogueableNpcScriptsInDialogue = new();
        public List<DialogueableNpcScript> AdditionalDialogueableNpcScriptsInDialogue =>
            _additionalDialogueableNpcScriptsInDialogue;

        // Events

        public delegate void OnDialogueExit(DialogueStarter dialogueStarter, ScriptableObject lastNode, bool force = false);
        public static event OnDialogueExit OnDialogueWillExitEvent;

        public delegate void OnDialogueDidExit(DialogueStarter dialogueStarter, ScriptableObject lastNode, bool force = false);
        public static event OnDialogueDidExit OnDialogueDidExitEvent;

        public delegate void OnPlayerResponseWillBeChosen(PlayerResponse playerResponse);
        public static event OnPlayerResponseWillBeChosen OnPlayerResponseWillBeChosenEvent;

        public delegate void OnPlayerResponseChosen(PlayerResponse playerResponse);
        public static event OnPlayerResponseChosen OnPlayerResponseHasBeenChosenEvent;

        // Camera info

        private bool _autoCamera = true;
        public bool AutoCamera => _autoCamera;

        private Vector2 _customCameraPosition;
        public Vector2 CustomCameraPosition => _customCameraPosition;

        public void SetAutoCamera(bool autoCamera)
        {
            _autoCamera = autoCamera;
        }

        public void SetCustomCameraPosition(Vector2 customCameraPosition)
        {
            _customCameraPosition = customCameraPosition;
        }

        // Scripting info

        private bool _customScriptingEnabled;
        public bool CustomScriptingEnabled => _customScriptingEnabled;

        public void SetCustomScriptingEnabled(bool customScriptingEnabled)
        {
            _customScriptingEnabled = customScriptingEnabled;
        }

        private bool _isPaused;
        public bool IsPaused => _isPaused;

        private bool _willForcefullyExited;
        public bool WillForcefullyExited => _willForcefullyExited;

        // Bot info

        private bool _autoFlipped = true;
        public bool AutoFlipped => _autoFlipped;

        public void SetAutoFlipped(bool autoFlipped)
        {
            _autoFlipped = autoFlipped;
        }

        public void SetInDialogue(bool inDialogue)
        {
            _inDialogue = inDialogue;
        }

        public void SetMainBotScriptInDialogue(DialogueableNpcScript dialogueableNpcScript)
        {
            _mainDialogueableNpcScriptInDialogue = dialogueableNpcScript;
            dialogueableNpcScript.SetInDialogue(true);
        }

        public void SetAdditionalBotScriptsInDialogue(List<int> additionalBotTags)
        {
            _additionalDialogueableNpcScriptsInDialogue = new List<DialogueableNpcScript>();

            foreach (int additionalBotTag in additionalBotTags)
            {
                DialogueableNpcScript additionalDialogueableNpcScript =
                    DialogueableNpcScript.GetWithTag(additionalBotTag);

                if (additionalDialogueableNpcScript == null)
                {
                    Debug.LogError("Bot with such tag does not exist! BotTag: " + additionalBotTag);

                    continue;
                }

                AdditionalDialogueableNpcScriptsInDialogue.Add(additionalDialogueableNpcScript);
                additionalDialogueableNpcScript.SetInDialogue(true);
            }
        }

        //

        private void OnDialogueExecute(DialogueStarter dialogueStarter, DialogueableNpcScript dialogueableNpcScript)
        {
            _inDialogue = true;

            Instance.SetMainBotScriptInDialogue(dialogueableNpcScript);
            Instance.SetAdditionalBotScriptsInDialogue(dialogueStarter.AdditionalDialogueableNpcTags);

            _currentDialogueStarter = dialogueStarter;
        }

        private void OnDialogueLinePresenterConfigured(DialogueLinePresenterScript dialogueLinePresenterScript)
        {
            if (CurrentDialoguePresenterScripts.Contains(dialogueLinePresenterScript) == false)
            {
                CurrentDialoguePresenterScripts.Add(dialogueLinePresenterScript);
            }
        }

        //

        private void CacheDialogueStarters()
        {
            _dialogueStarters = new Dictionary<string, DialogueStarter>();

            foreach (GameObject gameObjectInScene in GetGameObjectsInScene())
            {
                if (!gameObjectInScene.TryGetComponent(out DialogueableNpcScript dialogueableNpcScript)) continue;
                if (dialogueableNpcScript.TalkToLinePack is null) continue;

                foreach (DialogueStarter dialogueStarter in
                         dialogueableNpcScript.TalkToLinePack.GetAllDialogueStarters())
                {
                    if (dialogueStarter.NodesCached == false)
                    {
                        dialogueStarter.CacheNodes();
                    }

                    if (_dialogueStarters.ContainsKey(dialogueStarter.DialogueStarterName))
                    {
                        continue;
                    }

                    _dialogueStarters.Add(dialogueStarter.DialogueStarterName, dialogueStarter);
                }
            }
        }

        public void WipeBotScriptsInDialogue()
        {
            if (_mainDialogueableNpcScriptInDialogue is not null)
            {
                _mainDialogueableNpcScriptInDialogue.SetInDialogue(false);
            }

            foreach (DialogueableNpcScript dialogueableNpcScript in AdditionalDialogueableNpcScriptsInDialogue)
            {
                dialogueableNpcScript.SetInDialogue(false);
            }

            _mainDialogueableNpcScriptInDialogue = null;
            _additionalDialogueableNpcScriptsInDialogue = new List<DialogueableNpcScript>();
        }

        public void UpdateMainBotScriptInDialogue(DialogueableNpcScript dialogueableNpcScript)
        {
            if (_mainDialogueableNpcScriptInDialogue == dialogueableNpcScript)
            {
                return;
            }

            if (AdditionalDialogueableNpcScriptsInDialogue.Contains(dialogueableNpcScript))
            {
                AdditionalDialogueableNpcScriptsInDialogue.Remove(dialogueableNpcScript);
            }

            if (AdditionalDialogueableNpcScriptsInDialogue.Contains(_mainDialogueableNpcScriptInDialogue) == false)
            {
                AdditionalDialogueableNpcScriptsInDialogue.Add(_mainDialogueableNpcScriptInDialogue);
            }

            _mainDialogueableNpcScriptInDialogue = dialogueableNpcScript;
            _mainDialogueableNpcScriptInDialogue.SetInDialogue(true);
        }

        public void PauseDialogue()
        {
            _isPaused = true;
        }

        public void UnpauseDialogue()
        {
            _isPaused = false;
        }

        public void ForceExitDialogue()
        {
            _willForcefullyExited = true;
        }

        private List<int> GetBotTagsInDialogue()
        {
            List<int> resultList = new List<int>();

            if (_mainDialogueableNpcScriptInDialogue == null)
            {
                Debug.LogError("MainBotScriptInDialogue is null");

                return resultList;
            }

            resultList.Add(_mainDialogueableNpcScriptInDialogue.DialogueableTag);

            foreach (DialogueableNpcScript dialogueableNpcScript in AdditionalDialogueableNpcScriptsInDialogue)
            {
                resultList.Add(dialogueableNpcScript.DialogueableTag);
            }

            return resultList;
        }

        public DialogueStarter GetDialogueStarterWithName(string dialogueStarterName)
        {
            if (_dialogueStarters.ContainsKey(dialogueStarterName) == false)
            {
                Debug.LogError("DialogueStarter with such name does not exist! Name: " + dialogueStarterName);
                return null;
            }

            return _dialogueStarters[dialogueStarterName];
        }

        //

        public void ExitDialogue(ScriptableObject lastNode, bool force = false)
        {
            if (force)
            {
                _willForcefullyExited = false;
            }

            DialogueStarter dialogueStarter = _currentDialogueStarter;

            try
            {
                OnDialogueWillExitEvent?.Invoke(dialogueStarter, lastNode, force: force);
            }
            catch (Exception e)
            {
                Debug.LogError("Error with OnDialogueWillExitEvent: " + e + "\n" + e.StackTrace);
            }

            //

            WipeBotScriptsInDialogue();

            _inDialogue = false;

            //

            _autoFlipped = true;

            _autoCamera = true;
            _customCameraPosition = new Vector2();

            _customScriptingEnabled = false;

            _currentDialogueStarter = null;

            //

            try
            {
                OnDialogueDidExitEvent?.Invoke(dialogueStarter, lastNode, force: force);
            }
            catch (Exception e)
            {
                Debug.LogError("Error with OnDialogueDidExitEvent: " + e + "\n" + e.StackTrace);
            }
        }

        private IEnumerator ChoosePlayerResponseWhenPausedCoroutine(PlayerResponse playerResponse)
        {
            yield return new WaitUntil(() => _isPaused == false);

            ProcessPlayerResponse(playerResponse);
        }

        public void ChoosePlayerResponse(PlayerResponse playerResponse)
        {
            try
            {
                OnPlayerResponseWillBeChosenEvent?.Invoke(playerResponse);
            }
            catch (Exception e)
            {
                Debug.LogError("Error with OnPlayerResponseWillBeChosenEvent: " + e + "\n" + e.StackTrace);
            }

            if (_isPaused)
            {
                StartCoroutine(ChoosePlayerResponseWhenPausedCoroutine(playerResponse));
                return;
            }

            ProcessPlayerResponse(playerResponse);
        }

        private void ProcessPlayerResponse(PlayerResponse playerResponse)
        {
            playerResponse.OnUse();

            if (_willForcefullyExited)
            {
                ExitDialogue(playerResponse, force: true);
                return;
            }

            if (playerResponse.Lines.Length > 0)
            {
                PlayerDialogueableScript.Instance.SetPlayerResponse(playerResponse);
            }
            else
            {
                if (playerResponse.NextNpcResponse)
                {
                    playerResponse.NextNpcResponse.GetDialogueableNpcScript()
                        .SetNpcResponse(playerResponse.NextNpcResponse);
                }
                else
                {
                    ExitDialogue(playerResponse);
                }
            }

            try
            {
                OnPlayerResponseHasBeenChosenEvent?.Invoke(playerResponse);
            }
            catch (Exception e)
            {
                Debug.LogError("Error with OnPlayerResponseHasBeenChosenEvent: " + e + "\n" + e.StackTrace);
            }
        }

        public void EndPlayerResponse(PlayerResponse playerResponse)
        {
            if (_willForcefullyExited)
            {
                ExitDialogue(playerResponse, force: true);
                return;
            }

            if (_isPaused)
            {
                StartCoroutine(EndPlayerResponseWhenPausedCoroutine(playerResponse));
                return;
            }

            if (playerResponse.NextNpcResponse != null)
            {
                DialogueableNpcScript nextDialogueableNpcScript =
                    playerResponse.NextNpcResponse.GetDialogueableNpcScript();

                if (nextDialogueableNpcScript == null)
                {
                    Debug.LogError(
                        $"Error with retrieving next DialogueableNpcScript. PlayerResponse: {playerResponse}");
                    ExitDialogue(playerResponse);
                    return;
                }

                nextDialogueableNpcScript.SetNpcResponse(playerResponse.NextNpcResponse);
            }
            else if (playerResponse.NextChooser != null)
            {
                PlayerDialogueableScript.Instance.SetChooser(playerResponse.NextChooser);
            }
            else
            {
                ExitDialogue(playerResponse);
            }
        }

        private IEnumerator EndPlayerResponseWhenPausedCoroutine(PlayerResponse playerResponse)
        {
            yield return new WaitUntil(() => _isPaused == false);

            EndPlayerResponse(playerResponse);
        }

        public void EndNpcResponse(NpcResponse npcResponse)
        {
            if (_willForcefullyExited)
            {
                ExitDialogue(npcResponse, force: true);
                return;
            }

            if (_isPaused)
            {
                StartCoroutine(EndNpcResponseWhenPausedCoroutine(npcResponse));
                return;
            }

            if (npcResponse.NextChooser != null)
            {
                PlayerDialogueableScript.Instance.SetChooser(npcResponse.NextChooser);
            }
            else if (npcResponse.NextPlayerResponse != null)
            {
                PlayerDialogueableScript.Instance.SetPlayerResponse(npcResponse.NextPlayerResponse);
            }
            else if (npcResponse.NextNpcResponse != null)
            {
                DialogueableNpcScript nextDialogueableNpcScript =
                    npcResponse.NextNpcResponse.GetDialogueableNpcScript();

                if (nextDialogueableNpcScript == null)
                {
                    Debug.LogError($"Error with retrieving next DialogueableNpcScript. NpcResponse: {npcResponse}");
                    ExitDialogue(npcResponse);
                    return;
                }

                nextDialogueableNpcScript.SetNpcResponse(npcResponse.NextNpcResponse);
            }
            else
            {
                ExitDialogue(npcResponse);
            }
        }

        private IEnumerator EndNpcResponseWhenPausedCoroutine(NpcResponse npcResponse)
        {
            yield return new WaitUntil(() => _isPaused == false);

            EndNpcResponse(npcResponse);
        }

        private void OnDestroy()
        {
            _instance = null;

            DialogueStarter.OnDialogueExecuteEvent -= OnDialogueExecute;
            DialogueLinePresenterScript.OnDialogueLinePresenterConfiguredEvent -= OnDialogueLinePresenterConfigured;
        }

        private static List<GameObject> GetGameObjectsInScene()
        {
            List<GameObject> rootObjects = new List<GameObject>();
            SceneManager.GetActiveScene().GetRootGameObjects(rootObjects);

            List<GameObject> gameObjects = new List<GameObject>();

            foreach (var rootObject in rootObjects)
            {
                gameObjects.Add(rootObject);
                gameObjects.AddRange(GetChildren(rootObject));
            }

            return gameObjects;
        }

        private static List<GameObject> GetChildren(GameObject gameObject)
        {
            List<GameObject> children = new List<GameObject>();

            foreach (Transform child in gameObject.transform)
            {
                if (child is null) continue;

                children.Add(child.gameObject);
                children.AddRange(GetChildren(child.gameObject));
            }

            return children;
        }
    }
}