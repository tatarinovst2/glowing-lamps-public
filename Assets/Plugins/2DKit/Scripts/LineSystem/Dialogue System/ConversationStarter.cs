using UnityEngine;
using System.Collections.Generic;

namespace Kit.Dialogue
{
    public class ConversationStarter : ScriptableObject
    {
        [SerializeField] private NpcResponse _npcResponse;
        public NpcResponse NpcResponse => _npcResponse;

        public delegate void OnConversationExecute(ConversationStarter conversationStarter);
        public static OnConversationExecute OnConversationExecuteEvent;

        public void Execute(DialogueableNpcScript dialogueableNpcScript)
        {
            OnConversationExecuteEvent?.Invoke(this);

            SetNpcResponsesAsConversational(_npcResponse);
            dialogueableNpcScript.SetNpcResponse(_npcResponse, forDialogue: false);
        }

        private void SetNpcResponsesAsConversational(NpcResponse npcResponse)
        {
            npcResponse.SetNpcResponseOrigin(NpcResponseOrigin.Conversation);

            if (npcResponse.NextNpcResponse is not null)
            {
                SetNpcResponsesAsConversational(npcResponse.NextNpcResponse);
            }
        }

        public void InitializeMain(NpcResponse npcResponse)
        {
            _npcResponse = npcResponse;
        }

        public List<int> GetDialogueableNpcTags()
        {
            return GetDialogueableNpcTags(_npcResponse);
        }

        private List<int> GetDialogueableNpcTags(NpcResponse npcResponse)
        {
            List<int> dialogueableNpcsTags = new List<int>();

            if (npcResponse.DialogueableNpcTag == 0)
            {
                return dialogueableNpcsTags;
            }

            dialogueableNpcsTags.Add(npcResponse.DialogueableNpcTag);

            if (npcResponse.NextNpcResponse is not null)
            {
                dialogueableNpcsTags.AddRange(GetDialogueableNpcTags(npcResponse.NextNpcResponse));
            }

            return dialogueableNpcsTags;
        }
    }
}
