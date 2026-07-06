using System;
using System.Collections.Generic;
using System.Text;
using Kit.Items;
using UnityEngine;
using Kit.Localization;
using Kit.Saving;
using UnityEngine.Serialization;
using Kit.Lines;
using Kit.Messages;
using UnityEditor;

namespace Kit.Dialogue
{
    [Serializable]
    public class LockByItem
    {
        [SerializeField]
        private Item _item;
        public Item Item => _item;

        [SerializeField]
        private int _amount;
        public int Amount => _amount;

        [SerializeField]
        private bool _useOnChoice;
        public bool UseOnChoice => _useOnChoice;

        [SerializeField]
        private int _amountToUseOnChoice;
        public int AmountToUseOnChoice => _amountToUseOnChoice;

        [SerializeField]
        private bool _transferToNpc;
        public bool TransferToNpc => _transferToNpc;

        [SerializeField]
        private int _npcTagToTransferTo;
        public int NpcTagToTransferTo => _npcTagToTransferTo;

        public LockByItem(Item item, int amount, bool useOnChoice, int amountToUseOnChoice, bool transferToNpc, int npcTagToTransferTo)
        {
            _item = item;
            _amount = amount;
            _useOnChoice = useOnChoice;
            _amountToUseOnChoice = amountToUseOnChoice;
            _transferToNpc = transferToNpc;
            _npcTagToTransferTo = npcTagToTransferTo;
        }
    }

    [Serializable]
    public class LockByNpcItem
    {
        [SerializeField]
        private Item _item;
        public Item Item => _item;

        [SerializeField]
        private int _amount;
        public int Amount => _amount;

        [SerializeField]
        private int _npcTag;
        public int NpcTag => _npcTag;

        [SerializeField]
        private bool _useOnChoice;
        public bool UseOnChoice => _useOnChoice;

        [SerializeField]
        private int _amountToUseOnChoice;
        public int AmountToUseOnChoice => _amountToUseOnChoice;

        [SerializeField]
        private bool _transferToPlayer;
        public bool TransferToPlayer => _transferToPlayer;

        public LockByNpcItem(Item item, int amount, int npcTag, bool useOnChoice, int amountToUseOnChoice, bool transferToPlayer)
        {
            _item = item;
            _amount = amount;
            _npcTag = npcTag;
            _useOnChoice = useOnChoice;
            _amountToUseOnChoice = amountToUseOnChoice;
            _transferToPlayer = transferToPlayer;
        }
    }

    [System.Serializable]
    [CreateAssetMenu(menuName = "Kit/Lines/PlayerResponse")]
    public class PlayerResponse : ScriptableObject, ILocalizable
    {
        [FormerlySerializedAs("lines")]
        [SerializeField]
        private Line[] _lines;

        public Line[] Lines => _lines;

        [FormerlySerializedAs("textData")]
        [SerializeField]
        private TextData _textData;

        public TextData TextData => _textData;

        [Header("Requires Line System Saving if true!")] [FormerlySerializedAs("hideByDefault")]
        [SerializeField]
        private bool _hideByDefault;

        public bool HideByDefault => _hideByDefault;

        [FormerlySerializedAs("_playerResponseItemName")]
        [FormerlySerializedAs("playerResponseName")] [FormerlySerializedAs("choiceName")]
        [SerializeField]
        private string _playerResponseName;

        public string PlayerResponseName => _playerResponseName;
        
        public string LocalizableName => _playerResponseName;

        [FormerlySerializedAs("_npcResponse")]
        [FormerlySerializedAs("_botResponse")]
        [Header("Goes to either")]
        [FormerlySerializedAs("botResponse")]
        [SerializeField]
        private NpcResponse _nextNpcResponse;

        public NpcResponse NextNpcResponse => _nextNpcResponse;

        [FormerlySerializedAs("_chooser")]
        [Header("Or")]
        [FormerlySerializedAs("playerResponse")]
        [FormerlySerializedAs("chooser")]
        [SerializeField]
        private Chooser _nextChooser;

        public Chooser NextChooser => _nextChooser;

        [FormerlySerializedAs("_lockByItems")] [SerializeField]
        private List<LockByItem> _locksByItems = new();
        public List<LockByItem> LocksByItems => _locksByItems;

        [SerializeField]
        private List<LockByNpcItem> _locksByNpcItems = new();
        public List<LockByNpcItem> LocksByNpcItems => _locksByNpcItems;

        [SerializeField]
        private bool _showResponseIfLockedByItemsByItems;
        public bool ShowResponseIfLockedByItems => _showResponseIfLockedByItemsByItems;

        public bool IsLockedByItems()
        {
            foreach (LockByItem lockByItem in _locksByItems)
            {
                if (ItemSystem.Instance.ContainsActiveItemCell(lockByItem.Item.Name, out ItemCell itemCell))
                {
                    if (itemCell.CurrentAmount < lockByItem.Amount)
                    {
                        return true;
                    }
                }
                else
                {
                    return true;
                }
            }

            return false;
        }

        public string GetLockReason()
        {
            Message notEnoughItemMessage = MessageSystem.Instance.GetMessage("not_enough_item");

            List<string> reasons = new();

            foreach (LockByItem lockByItem in _locksByItems)
            {
                if (ItemSystem.Instance.ContainsActiveItemCell(lockByItem.Item.Name, out ItemCell itemCell))
                {
                    if (itemCell.CurrentAmount < lockByItem.Amount)
                    {
                        reasons.Add(notEnoughItemMessage.TextData.StringForCurrentLanguage() + " " + lockByItem.Item.TextData.StringForCurrentLanguage());
                    }
                }
                else
                {
                    reasons.Add(notEnoughItemMessage.TextData.StringForCurrentLanguage() + " " + lockByItem.Item.TextData.StringForCurrentLanguage());
                }
            }

            return string.Join("; ", reasons);
        }

        [NonSerialized] private bool _isHidden;
        public bool IsHidden => _isHidden;

        [NonSerialized] private bool _hasBeenUsed;
        public bool HasBeenUsed => _hasBeenUsed;

        public void SetHidden(bool isHidden)
        {
            _isHidden = isHidden;

            SaveSystem.SavePrefs.SetBool("PlayerResponse" + _playerResponseName + "IsHidden", _isHidden,
                sceneSensitive: true);
        }

        public void OnUse()
        {
            _hasBeenUsed = true;

            SaveSystem.SavePrefs.SetBool("PlayerResponse" + _playerResponseName + "HasBeenUsed", _hasBeenUsed,
                sceneSensitive: true);
        }

        public void InitializeBase(PlayerResponseYamlData playerResponseYamlData)
        {
            _playerResponseName = playerResponseYamlData.PlayerResponseName;
            _hideByDefault = playerResponseYamlData.HideByDefault;

            _showResponseIfLockedByItemsByItems = playerResponseYamlData.ShowResponseIfLockedByItems;
        }

        public void InitializeMain(Line[] lines, NpcResponse nextNpcResponse, Chooser nextChooser)
        {
            _lines = lines;
            _nextNpcResponse = nextNpcResponse;
            _nextChooser = nextChooser;
        }
        
#if UNITY_EDITOR
        public void FillLocksByItems(List<LockByItemYamlData> lockByItems)
        {
            if (lockByItems.Count == 0)
            {
                return;
            }

            static List<Item> GetAllItems()
            {
                List<Item> items = new List<Item>();
                string[] guids = AssetDatabase.FindAssets("t:Item");

                foreach (string guid in guids)
                {
                    string path = AssetDatabase.GUIDToAssetPath(guid);
                    Item asset = AssetDatabase.LoadAssetAtPath<Item>(path);

                    if (asset != null)
                    {
                        items.Add(asset);
                    }
                }

                return items;
            }

            List<Item> allItems = GetAllItems();

            _locksByItems = new List<LockByItem>();

            foreach (LockByItemYamlData lockByItemYamlData in lockByItems)
            {
                foreach (Item item in allItems)
                {
                    if (lockByItemYamlData.ItemName == item.Name)
                    {
                        LockByItem lockByItem = new LockByItem(item, lockByItemYamlData.Amount, lockByItemYamlData.UseOnChoice,
                            lockByItemYamlData.AmountToUseOnChoice, lockByItemYamlData.TransferToNpc, lockByItemYamlData.NpcTagToTransferTo);
                        _locksByItems.Add(lockByItem);
                    }
                }
            }
        }

        public void FillLocksByNpcItems(List<LockByNpcItemYamlData> lockByNpcItems)
        {
            if (lockByNpcItems.Count == 0)
            {
                return;
            }

            static List<Item> GetAllItems()
            {
                List<Item> items = new List<Item>();
                string[] guids = AssetDatabase.FindAssets("t:Item");

                foreach (string guid in guids)
                {
                    string path = AssetDatabase.GUIDToAssetPath(guid);
                    Item asset = AssetDatabase.LoadAssetAtPath<Item>(path);

                    if (asset != null)
                    {
                        items.Add(asset);
                    }
                }

                return items;
            }

            List<Item> allItems = GetAllItems();

            _locksByNpcItems = new List<LockByNpcItem>();

            foreach (LockByNpcItemYamlData lockByBotItemYamlData in lockByNpcItems)
            {
                foreach (Item item in allItems)
                {
                    if (lockByBotItemYamlData.ItemName == item.Name)
                    {
                        LockByNpcItem lockByNpcItem = new LockByNpcItem(item, lockByBotItemYamlData.Amount, lockByBotItemYamlData.NpcTag, lockByBotItemYamlData.UseOnChoice,
                            lockByBotItemYamlData.AmountToUseOnChoice, lockByBotItemYamlData.TransferToPlayer);
                        _locksByNpcItems.Add(lockByNpcItem);
                    }
                }
            }
        }
#endif

        public void Localize(TextData textData)
        {
            _textData = textData;
        }
        
        public void Localize(Localize localizedLine)
        {
            _textData = localizedLine.TextData;
        }

        public void NoLoad()
        {
            _isHidden = _hideByDefault;
            _hasBeenUsed = false;
        }

        public void Load()
        {
            _isHidden = SaveSystem.SavePrefs.GetBool("PlayerResponse" + _playerResponseName + "IsHidden",
                _hideByDefault, sceneSensitive: true);
            _hasBeenUsed = SaveSystem.SavePrefs.GetBool("PlayerResponse" + _playerResponseName + "HasBeenUsed",
                sceneSensitive: true);
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("PlayerResponse: ");
            sb.Append(_playerResponseName);

            return sb.ToString();
        }
    }
}
