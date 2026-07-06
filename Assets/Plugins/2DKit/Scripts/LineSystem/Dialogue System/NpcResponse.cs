using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using Kit.Lines;

namespace Kit.Dialogue
{
    public enum NpcResponseOrigin
    {
        Dialogue,
        Conversation
    }

    [System.Serializable]
    [CreateAssetMenu(menuName = "Kit/Lines/BotResponse")]
    public class NpcResponse : ScriptableObject
    {
        [FormerlySerializedAs("lines")] [SerializeField]
        private Line[] _lines;

        public Line[] Lines => _lines;

        [Header("Fill one of the below")]
        [FormerlySerializedAs("chooser")]
        [FormerlySerializedAs("playerResponse")]
        [SerializeField]
        private Chooser _nextChooser;

        public Chooser NextChooser => _nextChooser;

        [FormerlySerializedAs("playerResponse")] [FormerlySerializedAs("choice")] [SerializeField]
        private PlayerResponse _nextPlayerResponse;

        public PlayerResponse NextPlayerResponse => _nextPlayerResponse;

        [FormerlySerializedAs("botResponse")] [FormerlySerializedAs("_npcResponse")] [SerializeField]
        private NpcResponse _nextNpcResponse;

        public NpcResponse NextNpcResponse => _nextNpcResponse;

        [Header("---")] [SerializeField] private int _dialogueableNpcTag;
        public int DialogueableNpcTag => _dialogueableNpcTag;

        [SerializeField] private string _npcResponseName;
        public string NpcResponseName => _npcResponseName;

        [NonSerialized] private NpcResponseOrigin _npcResponseOrigin = NpcResponseOrigin.Dialogue;
        public NpcResponseOrigin NpcResponseOrigin => _npcResponseOrigin;

        public DialogueableNpcScript GetDialogueableNpcScript()
        {
            if (_dialogueableNpcTag == 0)
            {
                return DialogueSystem.Instance.MainDialogueableNpcScriptInDialogue;
            }

            return DialogueableNpcScript.GetWithTag(_dialogueableNpcTag);
        }

        public void InitializeBase(NpcResponseYamlData npcResponseYamlData)
        {
            _npcResponseName = npcResponseYamlData.NpcResponseName;
            _dialogueableNpcTag = npcResponseYamlData.DialogueableNpcTag;
        }

        public void InitializeMain(Line[] lines, NpcResponse nextNpcResponse, Chooser nextChooser,
            PlayerResponse nextPlayerResponse)
        {
            _lines = lines;
            _nextNpcResponse = nextNpcResponse;
            _nextChooser = nextChooser;
            _nextPlayerResponse = nextPlayerResponse;
        }

        public void SetNpcResponseOrigin(NpcResponseOrigin npcResponseOrigin)
        {
            _npcResponseOrigin = npcResponseOrigin;
        }
    }
}