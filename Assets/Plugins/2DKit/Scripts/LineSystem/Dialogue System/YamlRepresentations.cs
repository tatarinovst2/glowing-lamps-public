using System;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.Serialization;

namespace Kit.Dialogue
{
    [Serializable]
    public class ConversationYamlData
    {
        [SerializeField] private string _path;
        [SerializeField] private string _linesLocalizationPath;
        [SerializeField] private ConversationStarterYamlData _conversationStarter;
        [SerializeField] private List<NpcResponseYamlData> _npcResponses = new();

        public string Path
        {
            get => _path;
            set => _path = value;
        }

        public string LinesLocalizationPath
        {
            get => _linesLocalizationPath;
            set => _linesLocalizationPath = value;
        }

        public ConversationStarterYamlData ConversationStarter
        {
            get => _conversationStarter;
            set => _conversationStarter = value;
        }

        public List<NpcResponseYamlData> NpcResponses
        {
            get => _npcResponses;
            set => _npcResponses = value;
        }

        public NpcResponseYamlData GetNpcResponseWithName(string npcResponseName)
        {
            return NpcResponses.Find(npcResponse => npcResponse.NpcResponseName == npcResponseName);
        }

        public List<string> GetLineNames()
        {
            List<string> lineNames = new List<string>();

            foreach (NpcResponseYamlData npcResponseYamlData in _npcResponses)
            {
                lineNames.AddRange(npcResponseYamlData.LineNames);
            }

            return lineNames;
        }
    }

    [Serializable]
    public class ConversationStarterYamlData
    {
        [SerializeField] private string _conversationStarterName = "";
        [SerializeField] private string _npcResponseName = "";

        public string ConversationStarterName
        {
            get => _conversationStarterName;
            set => _conversationStarterName = value;
        }

        public string NpcResponseName
        {
            get => _npcResponseName;
            set => _npcResponseName = value;
        }
    }

    [Serializable]
    public class DialogueYamlData
    {
        [SerializeField] private string _path;
        [SerializeField] private string _linesLocalizationPath;
        [SerializeField] private string _chooserResponsesLocalizationPath;
        [SerializeField] private DialogueStarterYamlData _dialogueStarter;
        [SerializeField] private List<NpcResponseYamlData> _npcResponses = new();
        [SerializeField] private List<PlayerResponseYamlData> _playerResponses = new();
        [SerializeField] private List<ChooserYamlData> _choosers = new();

        public string Path
        {
            get => _path;
            set => _path = value;
        }

        public string LinesLocalizationPath
        {
            get => _linesLocalizationPath;
            set => _linesLocalizationPath = value;
        }

        public string ChooserResponsesLocalizationPath
        {
            get => _chooserResponsesLocalizationPath;
            set => _chooserResponsesLocalizationPath = value;
        }

        public DialogueStarterYamlData DialogueStarter
        {
            get => _dialogueStarter;
            set => _dialogueStarter = value;
        }

        public List<NpcResponseYamlData> NpcResponses
        {
            get => _npcResponses;
            set => _npcResponses = value;
        }

        public List<PlayerResponseYamlData> PlayerResponses
        {
            get => _playerResponses;
            set => _playerResponses = value;
        }

        public List<ChooserYamlData> Choosers
        {
            get => _choosers;
            set => _choosers = value;
        }

        public NpcResponseYamlData GetNpcResponseWithName(string npcResponseName)
        {
            return NpcResponses.Find(npcResponse => npcResponse.NpcResponseName == npcResponseName);
        }

        public PlayerResponseYamlData GetPlayerResponseWithName(string playerResponseName)
        {
            return PlayerResponses.Find(playerResponse => playerResponse.PlayerResponseName == playerResponseName);
        }

        public ChooserYamlData GetChooserWithName(string chooserName)
        {
            return Choosers.Find(chooser => chooser.ChooserName == chooserName);
        }

        public List<string> GetLineNames()
        {
            List<string> lineNames = new List<string>();

            foreach (NpcResponseYamlData npcResponseYamlData in _npcResponses)
            {
                lineNames.AddRange(npcResponseYamlData.LineNames);
            }

            foreach (PlayerResponseYamlData playerResponseYamlData in _playerResponses)
            {
                lineNames.AddRange(playerResponseYamlData.LineNames);
            }

            return lineNames;
        }
    }

    [Serializable]
    public class DialogueStarterYamlData
    {
        [SerializeField] private string _dialogueStarterName;
        [SerializeField] private string _npcResponseName = "";
        [SerializeField] private string _playerResponseName = "";
        [SerializeField] private string _chooserName = "";
        [SerializeField] private bool _canBeRepeatedlyExecuted;
        [SerializeField] private bool _autoCamera = true;
        [SerializeField] private List<float> _customCameraPosition = new(); 
        [SerializeField] private List<int> _additionalDialogueableNpcTags = new();
        [SerializeField] private bool _autoFlipCharacters = true;
        [SerializeField] private bool _customScriptingForDialogueEnabled;
        [SerializeField] private string _dialogueStartConfiguration = "Immediate";

        public string DialogueStarterName
        {
            get => _dialogueStarterName;
            set => _dialogueStarterName = value;
        }

        public string NpcResponseName
        {
            get => _npcResponseName;
            set => _npcResponseName = value;
        }

        public string PlayerResponseName
        {
            get => _playerResponseName;
            set => _playerResponseName = value;
        }

        public string ChooserName
        {
            get => _chooserName;
            set => _chooserName = value;
        }

        public bool CanBeRepeatedlyExecuted
        {
            get => _canBeRepeatedlyExecuted;
            set => _canBeRepeatedlyExecuted = value;
        }

        public bool AutoCamera
        {
            get => _autoCamera;
            set => _autoCamera = value;
        }

        public List<float> CustomCameraPosition
        {
            get => _customCameraPosition;
            set => _customCameraPosition = value;
        }

        public List<int> AdditionalDialogueableNpcTags
        {
            get => _additionalDialogueableNpcTags;
            set => _additionalDialogueableNpcTags = value;
        }

        public bool AutoFlipCharacters
        {
            get => _autoFlipCharacters;
            set => _autoFlipCharacters = value;
        }

        public bool CustomScriptingForDialogueEnabled
        {
            get => _customScriptingForDialogueEnabled;
            set => _customScriptingForDialogueEnabled = value;
        }

        public string DialogueStartConfiguration
        {
            get => _dialogueStartConfiguration;
            set => _dialogueStartConfiguration = value;
        }
    }

    [Serializable]
    public class NpcResponseYamlData
    {
        [SerializeField] private string _npcResponseName;
        [SerializeField] private List<string> _lineNames = new();
        [SerializeField] private string _nextNpcResponseName = "";
        [SerializeField] private string _nextPlayerResponseName = "";
        [SerializeField] private string _nextChooserName = "";
        [SerializeField] private int _dialogueableNpcTag;

        public string NpcResponseName
        {
            get => _npcResponseName;
            set => _npcResponseName = value;
        }

        public List<string> LineNames
        {
            get => _lineNames;
            set => _lineNames = value;
        }

        public string NextNpcResponseName
        {
            get => _nextNpcResponseName;
            set => _nextNpcResponseName = value;
        }

        public string NextPlayerResponseName
        {
            get => _nextPlayerResponseName;
            set => _nextPlayerResponseName = value;
        }

        public string NextChooserName
        {
            get => _nextChooserName;
            set => _nextChooserName = value;
        }

        public int DialogueableNpcTag
        {
            get => _dialogueableNpcTag;
            set => _dialogueableNpcTag = value;
        }

        [DefaultValue("")]
        public string Comment { get; set; } // Holds comment for visualizations
    }

    [Serializable]
    public class LockByItemYamlData
    {
        [SerializeField] private string _itemName;
        [SerializeField] private int _amount;
        [SerializeField] private bool _useOnChoice;
        [SerializeField] private int _amountToUseOnChoice; // By default (0), it acts the same as _amount
        [SerializeField] private bool _transferToNpc;
        [SerializeField] private int _npcTagToTransferTo; // By default (0), to current active NPC in dialogue

        public string ItemName
        {
            get => _itemName;
            set => _itemName = value;
        }

        public int Amount
        {
            get => _amount;
            set => _amount = value;
        }

        public bool UseOnChoice
        {
            get => _useOnChoice;
            set => _useOnChoice = value;
        }

        public int AmountToUseOnChoice
        {
            get => _amountToUseOnChoice;
            set => _amountToUseOnChoice = value;
        }

        public bool TransferToNpc
        {
            get => _transferToNpc;
            set => _transferToNpc = value;
        }

        public int NpcTagToTransferTo
        {
            get => _npcTagToTransferTo;
            set => _npcTagToTransferTo = value;
        }
    }

    [Serializable]
    public class LockByNpcItemYamlData
    {
        [SerializeField] private string _itemName;
        [SerializeField] private int _amount;
        [SerializeField] private int _npcTag;
        [SerializeField] private bool _useOnChoice;
        [SerializeField] private int _amountToUseOnChoice; // By default (0), it acts the same as _amount
        [SerializeField] private bool _transferToPlayer;

        public string ItemName
        {
            get => _itemName;
            set => _itemName = value;
        }

        public int Amount
        {
            get => _amount;
            set => _amount = value;
        }

        public int NpcTag
        {
            get => _npcTag;
            set => _npcTag = value;
        }

        public bool UseOnChoice
        {
            get => _useOnChoice;
            set => _useOnChoice = value;
        }

        public int AmountToUseOnChoice
        {
            get => _amountToUseOnChoice;
            set => _amountToUseOnChoice = value;
        }

        public bool TransferToPlayer
        {
            get => _transferToPlayer;
            set => _transferToPlayer = value;
        }
    }

    [Serializable]
    public class PlayerResponseYamlData
    {
        [SerializeField] private string _playerResponseName;
        [SerializeField] private List<string> _lineNames = new();
        [SerializeField] private string _nextNpcResponseName = "";
        [SerializeField] private string _nextChooserName = "";
        [SerializeField] private bool _hideByDefault;
        [SerializeField] private List<LockByItemYamlData> _locksByItems = new();
        [SerializeField] private List<LockByNpcItemYamlData> _locksByNpcItems = new();
        [SerializeField] private bool _showResponseIfLockedByItems;

        public string PlayerResponseName
        {
            get => _playerResponseName;
            set => _playerResponseName = value;
        }

        public List<string> LineNames
        {
            get => _lineNames;
            set => _lineNames = value;
        }

        public string NextNpcResponseName
        {
            get => _nextNpcResponseName;
            set => _nextNpcResponseName = value;
        }

        public string NextChooserName
        {
            get => _nextChooserName;
            set => _nextChooserName = value;
        }

        public bool HideByDefault
        {
            get => _hideByDefault;
            set => _hideByDefault = value;
        }

        public List<LockByItemYamlData> LocksByItems
        {
            get => _locksByItems;
            set => _locksByItems = value;
        }

        public List<LockByNpcItemYamlData> LocksByNpcItems
        {
            get => _locksByNpcItems;
            set => _locksByNpcItems = value;
        }

        public bool ShowResponseIfLockedByItems
        {
            get => _showResponseIfLockedByItems;
            set => _showResponseIfLockedByItems = value;
        }

        [DefaultValue("")]
        public string Comment { get; set; } // Holds comment for visualizations
    }

    [Serializable]
    public class ChooserYamlData
    {
        [SerializeField] private string _chooserName;
        [SerializeField] private List<string> _playerResponseNames = new();
        [SerializeField] private bool _shouldNotAppear;

        public string ChooserName
        {
            get => _chooserName;
            set => _chooserName = value;
        }

        public List<string> PlayerResponseNames
        {
            get => _playerResponseNames;
            set => _playerResponseNames = value;
        }

        public bool ShouldNotAppear
        {
            get => _shouldNotAppear;
            set => _shouldNotAppear = value;
        }

        [DefaultValue("")]
        public string Comment { get; set; } // Holds comment for visualizations
    }
}
