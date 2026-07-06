using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.Serialization;
using Kit.Saving;
using Kit.Lines;
using Object = UnityEngine.Object;

namespace Kit.Dialogue
{
    public enum GetLinesMode
    {
        All,
        OnlyPlayer,
        OnlyNpc
    }

    public enum DialogueStartConfiguration
    {
        Immediate,
        Closest,
        Left,
        Right
    }

    [Serializable]
    [CreateAssetMenu(menuName = "Kit/Lines/DialogueStarter")]
    public class DialogueStarter : ScriptableObject
    {
        [FormerlySerializedAs("_botResponse")]
        [Header("Fill one of the below")]
        [FormerlySerializedAs("enemyResponse")]
        [FormerlySerializedAs("botResponse")]
        [SerializeField]
        private NpcResponse _npcResponse;

        public NpcResponse NpcResponse => _npcResponse;

        [FormerlySerializedAs("chooser")] [SerializeField]
        private Chooser _chooser;

        public Chooser Chooser => _chooser;

        [FormerlySerializedAs("playerResponse")] [SerializeField]
        private PlayerResponse _playerResponse;

        public PlayerResponse PlayerResponse => _playerResponse;

        [FormerlySerializedAs("canBeRepeatedlyExecuted")] [SerializeField]
        private bool _canBeRepeatedlyExecuted;

        public bool CanBeRepeatedlyExecuted => _canBeRepeatedlyExecuted;

        [FormerlySerializedAs("dialogueStarterName")] [SerializeField]
        private string _dialogueStarterName;

        public string DialogueStarterName => _dialogueStarterName;

        [SerializeField] private bool _customScriptingForDialogueEnabled;
        public bool CustomScriptingForDialogueEnabled => _customScriptingForDialogueEnabled;

        [NonSerialized] private bool _wasExecuted;
        public bool WasExecuted => _wasExecuted;

        [NonSerialized] private bool _isOutdated;
        public bool IsOutdated => _isOutdated;

        [FormerlySerializedAs("additionalBotsInDialogueTags")] [SerializeField]
        private List<int> _additionalDialogueableNpcTags = new();
        public List<int> AdditionalDialogueableNpcTags => _additionalDialogueableNpcTags;

        [SerializeField]
        private bool _autoCamera = true;
        public bool AutoCamera => _autoCamera;
        [SerializeField]
        private Vector2 _customCameraPosition;
        public Vector2 CustomCameraPosition => _customCameraPosition;

        [FormerlySerializedAs("_autoFlipNpcsTowardsPlayer")] [FormerlySerializedAs("autoFlipped")] [SerializeField]
        private bool _autoFlipCharacters = true;
        public bool AutoFlipCharacters => _autoFlipCharacters;

        [SerializeField]
        private DialogueStartConfiguration _dialogueStartConfiguration;
        public DialogueStartConfiguration DialogueStartConfiguration => _dialogueStartConfiguration;

        [NonSerialized] private bool _nodesCached;
        public bool NodesCached => _nodesCached;

        [NonSerialized] private Dictionary<string, NpcResponse> _cachedNpcResponses = new();
        public Dictionary<string, NpcResponse> CachedNpcResponses => _cachedNpcResponses;

        [NonSerialized] private Dictionary<string, PlayerResponse> _cachedPlayerResponses = new();
        public Dictionary<string, PlayerResponse> CachedPlayerResponses => _cachedPlayerResponses;

        [NonSerialized] private Dictionary<string, Chooser> _cachedChoosers = new();
        public Dictionary<string, Chooser> CachedChoosers => _cachedChoosers;

        [NonSerialized] private List<ScriptableObject> _checkedObjects = new();

        public delegate void OnDialogueExecuted(DialogueStarter dialogueStarter,
            DialogueableNpcScript dialogueableNpcScript);

        public static event OnDialogueExecuted OnDialogueExecuteEvent;

        public bool CanBeExecuted()
        {
            if (_wasExecuted && _canBeRepeatedlyExecuted == false)
            {
                return false;
            }

            if (_isOutdated)
            {
                return false;
            }

            return true;
        }

        public void Execute(DialogueableNpcScript dialogueableNpcScript, ScriptableObject customStartingNode = null)
        {
            if (CanBeExecuted() == false)
            {
                Debug.LogError("This dialogue can not be executed: " + _dialogueStarterName +
                               " WasExecuted: " + _wasExecuted + " IsOutdated: " + _isOutdated);
            }

            // Clear conversation if it is in progress

            List<DialogueableNpcScript> dialogueableNpcScriptsInDialogue = new();

            foreach (int dialogueableNpcTag in _additionalDialogueableNpcTags)
            {
                if (dialogueableNpcTag == dialogueableNpcScript.DialogueableTag)
                {
                    continue;
                }

                DialogueableNpcScript someDialogueableNpcScript = DialogueableNpcScript.GetWithTag(dialogueableNpcTag);

                if (someDialogueableNpcScript != null)
                {
                    dialogueableNpcScriptsInDialogue.Add(someDialogueableNpcScript);
                }
            }

            dialogueableNpcScriptsInDialogue.Add(dialogueableNpcScript);

            foreach (DialogueableNpcScript someDialogueableNpcScript in dialogueableNpcScriptsInDialogue)
            {
                if (someDialogueableNpcScript.InConversation)
                {
                    ConversationScript.ExitConversationByForceForNpc(someDialogueableNpcScript);
                }
            }

            // Special case for CallerNpcScript

            // if (dialogueableNpcScript is CallerNpcScript)
            // {
            //     CallerNpcScript.Instance.gameObject.SetActive(true);
            // }

            // Event

            try
            {
                OnDialogueExecuteEvent?.Invoke(this, dialogueableNpcScript);
            }
            catch (Exception e)
            {
                Debug.LogError("OnDialogueExecuteEvent error: " + e.Message + "\n" + e.StackTrace);
            }

            // Main code

            DialogueSystem.Instance.SetAutoFlipped(_autoFlipCharacters);
            DialogueSystem.Instance.SetAutoCamera(_autoCamera);
            DialogueSystem.Instance.SetCustomCameraPosition(_customCameraPosition);
            DialogueSystem.Instance.SetCustomScriptingEnabled(_customScriptingForDialogueEnabled);

            _wasExecuted = true;

            if (customStartingNode != null)
            {
                if (customStartingNode is NpcResponse customNpcResponse)
                {
                    dialogueableNpcScript.SetNpcResponse(customNpcResponse);
                }
                else if (customStartingNode is Chooser customChooser)
                {
                    PlayerDialogueableScript.Instance.SetChooser(customChooser);
                }
                else if (customStartingNode is PlayerResponse customPlayerResponse)
                {
                    PlayerDialogueableScript.Instance.SetPlayerResponse(customPlayerResponse);
                }
                else
                {
                    Debug.LogError("Custom starting node is of invalid type in dialogue " + _dialogueStarterName);
                    DialogueSystem.Instance.ExitDialogue(null);
                }
            }
            else if (_npcResponse != null)
            {
                dialogueableNpcScript.SetNpcResponse(_npcResponse);
            }
            else if (_chooser != null)
            {
                PlayerDialogueableScript.Instance.SetChooser(_chooser);
            }
            else if (_playerResponse != null)
            {
                PlayerDialogueableScript.Instance.SetPlayerResponse(_playerResponse);
            }
            else
            {
                Debug.LogError("No NpcResponse, Chooser or PlayerResponse found in dialogue " + _dialogueStarterName);
                DialogueSystem.Instance.ExitDialogue(null);
            }
        }

        public void CacheNodes()
        {
            _checkedObjects.Clear();

            List<ScriptableObject> nodes = AddNodesRecursive(_npcResponse, _chooser, _playerResponse);

            foreach (ScriptableObject node in nodes)
            {
                if (node == null)
                {
                    StringBuilder stringBuilder = new();
                    stringBuilder.Append("Node is null in dialogue ");
                    stringBuilder.Append(DialogueStarterName);
                    stringBuilder.Append("\n");
                    stringBuilder.Append("Supposed type: ");
                    stringBuilder.Append(node is NpcResponse ? "NpcResponse" : node is PlayerResponse ? 
                        "PlayerResponse" : node is Chooser ? "Chooser" : "Unknown");
                    Debug.LogError(stringBuilder.ToString());
                    continue;
                }

                if (node is NpcResponse npcResponse)
                {
                    if (String.IsNullOrWhiteSpace(npcResponse.NpcResponseName))
                    {
                        Debug.LogWarning(
                            $"NpcResponse {npcResponse.name} NpcResponceName is empty." +
                            $"ScriptableObject's name will be used instead.");
                        _cachedNpcResponses[npcResponse.name] = npcResponse;
                        continue;
                    }

                    _cachedNpcResponses[npcResponse.NpcResponseName] = npcResponse;
                }
                else if (node is PlayerResponse playerResponse)
                {
                    if (String.IsNullOrWhiteSpace(playerResponse.PlayerResponseName))
                    {
                        Debug.LogWarning(
                            $"PlayerResponse {playerResponse.name} PlayerResponseName is empty." +
                            $"ScriptableObject's name will be used instead.");
                        _cachedPlayerResponses[playerResponse.name] = playerResponse;
                        continue;
                    }

                    _cachedPlayerResponses[playerResponse.PlayerResponseName] = playerResponse;
                }
                else if (node is Chooser chooser)
                {
                    if (String.IsNullOrWhiteSpace(chooser.ChooserName))
                    {
                        Debug.LogWarning(
                            $"Chooser {chooser.name} ChooserName is empty." +
                            $"ScriptableObject's name will be used instead.");
                        _cachedChoosers[chooser.name] = chooser;
                        continue;
                    }

                    _cachedChoosers[chooser.ChooserName] = chooser;
                }
            }

            _nodesCached = true;
        }

        private List<ScriptableObject> AddNodesRecursive(NpcResponse npcResponse, Chooser chooser,
            PlayerResponse playerResponse)
        {
            List<ScriptableObject> nodes = new();

            if (npcResponse != null)
            {
                if (_checkedObjects.Contains(npcResponse) == false)
                {
                    _checkedObjects.Add(npcResponse);

                    nodes.Add(npcResponse);

                    nodes.AddRange(
                        AddNodesRecursive(npcResponse.NextNpcResponse, npcResponse.NextChooser,
                            npcResponse.NextPlayerResponse));
                }
            }

            if (chooser != null)
            {
                if (_checkedObjects.Contains(chooser) == false)
                {
                    _checkedObjects.Add(chooser);

                    nodes.Add(chooser);

                    foreach (var playerChoice in chooser.PlayerResponses)
                    {
                        nodes.AddRange(AddNodesRecursive(null, null, playerChoice));
                    }
                }
            }

            if (playerResponse != null)
            {
                if (_checkedObjects.Contains(playerResponse) == false)
                {
                    _checkedObjects.Add(playerResponse);

                    nodes.Add(playerResponse);

                    nodes.AddRange(
                        AddNodesRecursive(playerResponse.NextNpcResponse, playerResponse.NextChooser, null));
                }
            }

            return nodes;
        }

        public Line[] GetLinesInDialogue(GetLinesMode getLinesMode = GetLinesMode.All)
        {
            if (_nodesCached == false)
            {
                CacheNodes();
            }

            List<Line> lines = new();

            if (getLinesMode is GetLinesMode.All or GetLinesMode.OnlyNpc)
            {
                foreach (var npcResponse in _cachedNpcResponses.Values)
                {
                    if (npcResponse != null)
                    {
                        lines.AddRange(npcResponse.Lines);
                    }
                }
            }

            if (getLinesMode is GetLinesMode.All or GetLinesMode.OnlyPlayer)
            {
                foreach (var playerResponse in _cachedPlayerResponses.Values)
                {
                    if (playerResponse != null)
                    {
                        lines.AddRange(playerResponse.Lines);
                    }
                }
            }

            return lines.ToArray();
        }

        public List<int> GetDialogueableNpcTags()
        {
            if (_nodesCached == false)
            {
                CacheNodes();
            }

            List<int> dialogueableNpcsTags = new();

            foreach (var npcResponse in _cachedNpcResponses.Values)
            {
                dialogueableNpcsTags.Add(npcResponse.DialogueableNpcTag);
            }

            return dialogueableNpcsTags.Distinct().ToList();
        }

        public PlayerResponse GetPlayerResponseWithName(string playerResponseName)
        {
            if (_nodesCached == false)
            {
                CacheNodes();
            }

            if (_cachedPlayerResponses.TryGetValue(playerResponseName, out PlayerResponse playerResponse))
            {
                return playerResponse;
            }

            Debug.LogError(
                $"PlayerResponse with name {playerResponseName} not found in dialogue {DialogueStarterName}");
            return null;
        }

        public NpcResponse GetNpcResponseWithName(string npcResponseName)
        {
            if (_nodesCached == false)
            {
                CacheNodes();
            }

            if (_cachedNpcResponses.TryGetValue(npcResponseName, out NpcResponse npcResponse))
            {
                return npcResponse;
            }

            Debug.LogError($"NpcResponse with name {npcResponseName} not found in dialogue {DialogueStarterName}");
            return null;
        }

        public Chooser GetChooserWithName(string chooserName)
        {
            if (_nodesCached == false)
            {
                CacheNodes();
            }

            if (_cachedChoosers.TryGetValue(chooserName, out Chooser chooser))
            {
                return chooser;
            }

            Debug.LogError($"Chooser with name {chooserName} not found in dialogue {DialogueStarterName}");
            return null;
        }

        public void Outdate()
        {
            _isOutdated = true;
        }

        public void InitializeBase(DialogueStarterYamlData dialogueStarterYamlData)
        {
            // Main data

            _dialogueStarterName = dialogueStarterYamlData.DialogueStarterName;
            _canBeRepeatedlyExecuted = dialogueStarterYamlData.CanBeRepeatedlyExecuted;

            // Additional data

            _additionalDialogueableNpcTags = dialogueStarterYamlData.AdditionalDialogueableNpcTags;

            _autoFlipCharacters = dialogueStarterYamlData.AutoFlipCharacters;

            _autoCamera = dialogueStarterYamlData.AutoCamera;

            if (dialogueStarterYamlData.CustomCameraPosition.Count == 2)
            {
                _customCameraPosition = new Vector2(dialogueStarterYamlData.CustomCameraPosition[0],
                    dialogueStarterYamlData.CustomCameraPosition[1]);
            }
            else
            {
                _customCameraPosition = Vector2.zero;
            }

            if (Enum.TryParse(dialogueStarterYamlData.DialogueStartConfiguration, out DialogueStartConfiguration dialogueStartConfiguration))
            {
                _dialogueStartConfiguration = dialogueStartConfiguration;
            }
            else
            {
                Debug.LogError($"DialogueStartConfiguration {dialogueStarterYamlData.DialogueStartConfiguration} is not valid.");
            }

            _customScriptingForDialogueEnabled = dialogueStarterYamlData.CustomScriptingForDialogueEnabled;
        }

        public void InitializeMain(NpcResponse npcResponse, Chooser chooser, PlayerResponse playerResponse)
        {
            _npcResponse = npcResponse;
            _chooser = chooser;
            _playerResponse = playerResponse;
        }

        public void NoLoad()
        {
            if (_nodesCached == false)
            {
                CacheNodes();
            }
            
            _wasExecuted = false;
            _isOutdated = false;
            
            foreach (var playerResponse in _cachedPlayerResponses.Values)
            {
                playerResponse.NoLoad();
            }
        }

        public void Load()
        {
            _wasExecuted = SaveSystem.SavePrefs.GetBool(_dialogueStarterName + "WasExecuted", sceneSensitive: true);
            _isOutdated = SaveSystem.SavePrefs.GetBool(_dialogueStarterName + "IsOutdated", sceneSensitive: true);
        }

        public void Save()
        {
            SaveSystem.SavePrefs.SetBool(_dialogueStarterName + "WasExecuted", _wasExecuted, sceneSensitive: true);
            SaveSystem.SavePrefs.SetBool(_dialogueStarterName + "IsOutdated", _isOutdated, sceneSensitive: true);
        }
    }
}