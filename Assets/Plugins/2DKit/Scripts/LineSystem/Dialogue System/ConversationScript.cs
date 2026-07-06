using System;
using System.Collections;
using System.Collections.Generic;
using Kit.Camera;
using UnityEngine;
using Kit.Saving;
using UnityEngine.Serialization;

namespace Kit.Dialogue
{
    internal enum ConversationExecutionTrigger
    {
        OnPlayerEnter,
        OnCameraEnter,
    }

    public class ConversationScript : MonoBehaviour, ISaveable
    {
        [SerializeField] private ConversationStarter _conversationStarter;
        public ConversationStarter ConversationStarter => _conversationStarter;

        public static List<ConversationScript> Active = new();

        [SerializeField] private string _conversationName;
        public string ConversationName => _conversationName;
        [SerializeField] private bool _repeatable;
        [SerializeField]
        private ConversationExecutionTrigger _conversationExecutionTrigger;

        [SerializeField]
        private List<ConversationBeaconScript> _conversationBeacons = new();

        private bool _wasExecuted;
        public bool WasExecuted => _wasExecuted;

        private bool _wasFinished;
        public bool WasFinished => _wasFinished;

        private bool _wasFinishedForcefully;
        public bool WasFinishedForcefully => _wasFinishedForcefully;

        private bool _isOutdated;
        public bool IsOutdated => _isOutdated;

        private bool _isPlayerInsideTrigger;

        private bool _isPaused;
        public bool IsPaused => _isPaused;

        public delegate void OnConversationDidExit(ConversationScript conversationScript, bool forced = false);
        public static event OnConversationDidExit OnConversationDidExitEvent;

        private void Awake()
        {
            Collider collider = GetComponent<Collider>();
            Collider2D collider2D = GetComponent<Collider2D>();

            if (collider is null && collider2D is null)
            {
                Debug.LogError($"No collider found for {name}!");
                enabled = false;
            }
        }

        private void Start()
        {
            if (_conversationStarter == null)
            {
                Debug.LogError("Dialogue starter is null");
                enabled = false;
            }

            if (_conversationStarter.NpcResponse == null)
            {
                Debug.LogError("Dialogue starter npc response is null");
                enabled = false;
            }
        }

        public void Outdate()
        {
            _isOutdated = true;

            if (Active.Contains(this))
            {
                ExitConversationByForce(this);
            }
        }

        public void Pause()
        {
            _isPaused = true;
        }

        public void Unpause()
        {
            _isPaused = false;
        }

        public void EndNpcResponse(NpcResponse npcResponse)
        {
            if (_isPaused)
            {
                StartCoroutine(EndNpcResponseWhenPausedCoroutine(npcResponse));
                return;
            }

            if (npcResponse.NextNpcResponse is null)
            {
                Exit();
                return;
            }

            DialogueableNpcScript nextDialogueableNpcScript = npcResponse.NextNpcResponse.GetDialogueableNpcScript();

            if (nextDialogueableNpcScript is null)
            {
                Debug.LogError($"Next npc response is null or has no dialogueable npc tag for {npcResponse.name}!" +
                               $"Exiting conversation...");

                Exit();
                return;
            }

            nextDialogueableNpcScript.SetNpcResponse(npcResponse.NextNpcResponse, forDialogue: false);
        }

        public static void EndNpcResponseStatic(NpcResponse npcResponse)
        {
            ConversationScript conversationScript = GetConversationScriptWithNpcResponse(npcResponse);
            
            if (conversationScript is null)
            {
                Debug.LogError($"Could not find conversation script with npc response {npcResponse.name}!");
                return;
            }

            conversationScript.EndNpcResponse(npcResponse);
        }

        private IEnumerator EndNpcResponseWhenPausedCoroutine(NpcResponse npcResponse)
        {
            while (_isPaused && _wasFinished == false && _isOutdated == false)
            {
                yield return null;
            }

            if (_wasFinished || _isOutdated)
            {
                yield break;
            }

            EndNpcResponse(npcResponse);
        }

        public static void ExitConversationByForce(ConversationScript conversationScript)
        {
            if (conversationScript is null)
            {
                Debug.LogError($"Trying to exit conversation with null conversation script!" +
                               $"All conversations will be exited!");

                foreach (ConversationScript currentConversationScript in Active)
                {
                    currentConversationScript.ExitByForce();
                }

                return;
            }

            conversationScript.ExitByForce();
        }

        public static void ExitConversationByForceForNpc(DialogueableNpcScript dialogueableNpcScript)
        {
            ConversationScript conversationScript = Active.Find(
                conversation => conversation._conversationStarter.GetDialogueableNpcTags().Contains(
                    dialogueableNpcScript.DialogueableTag));

            if (conversationScript is null)
            {
                Debug.LogError($"Could not find conversation script for dialogueable npc with tag {dialogueableNpcScript.DialogueableTag}!");
                return;
            }

            conversationScript.ExitByForce();
        }

        public void ExitByForce()
        {
            Active.Remove(this);

            _wasFinished = true;
            _wasFinishedForcefully = true;

            if (_repeatable)
            {
                StartCoroutine(TryExecuteAfter(5f));
            }

            foreach (int dialogueableNpcTag in _conversationStarter.GetDialogueableNpcTags())
            {
                DialogueableNpcScript dialogueableNpcScript = DialogueableNpcScript.GetWithTag(dialogueableNpcTag);
                dialogueableNpcScript.SetInConversation(false);
                dialogueableNpcScript.ResetTalking(); // Clears whatever the npc is saying
            }

            foreach (ConversationBeaconScript conversationBeaconScript in _conversationBeacons)
            {
                conversationBeaconScript.Deactivate();
            }

            OnConversationDidExitEvent?.Invoke(this, forced: true);
        }

        private static void ExitConversation(ConversationScript conversationScript) // TODO: Do I ever need NpcResponse lastNpcResponse?
        {
            if (conversationScript is null)
            {
                Debug.LogError($"Trying to exit conversation with null conversation script!" +
                               $"All conversations will be exited!");

                foreach (ConversationScript currentConversationScript in Active)
                {
                    currentConversationScript.Exit();
                }

                return;
            }

            conversationScript.Exit();
        }

        private void Exit()
        {
            Active.Remove(this);

            _wasFinished = true;

            if (_repeatable)
            {
                StartCoroutine(TryExecuteAfter(5f));
            }

            foreach (int dialogueableNpcTag in _conversationStarter.GetDialogueableNpcTags())
            {
                DialogueableNpcScript dialogueableNpcScript = DialogueableNpcScript.GetWithTag(dialogueableNpcTag);
                dialogueableNpcScript.SetInConversation(false);
            }

            foreach (ConversationBeaconScript conversationBeaconScript in _conversationBeacons)
            {
                conversationBeaconScript.Deactivate();
            }

            OnConversationDidExitEvent?.Invoke(this);
        }

        private IEnumerator TryExecuteAfter(float seconds)
        {
            while (true)
            {
                yield return new WaitForSeconds(seconds);

                if (_isPlayerInsideTrigger == false ||
                    _isOutdated)
                {
                    break;
                }

                bool areNpcTalking = false;

                List<int> dialogueableNpcsTags = _conversationStarter.GetDialogueableNpcTags();

                foreach (int dialogueableNpcTag in dialogueableNpcsTags)
                {
                    DialogueableNpcScript dialogueableNpcScript = DialogueableNpcScript.GetWithTag(dialogueableNpcTag);

                    if (dialogueableNpcScript is null)
                    {
                        Debug.LogError($"Could not find dialogueable npc with tag {dialogueableNpcTag}!");
                        continue;
                    }

                    if (dialogueableNpcScript.IsTalking)
                    {
                        areNpcTalking = true;
                        break;
                    }
                }

                if (areNpcTalking)
                {
                    continue;
                }

                ExecuteConversation();
            }
        }

        public static ConversationScript GetConversationScriptWithNpcResponse(NpcResponse npcResponse)
        {
            foreach (ConversationScript conversationScript in Active)
            {
                if (conversationScript._conversationStarter.NpcResponse == npcResponse ||
                    conversationScript._conversationStarter.NpcResponse.NpcResponseName == npcResponse.NpcResponseName)
                {
                    return conversationScript;
                }

                if (conversationScript._conversationStarter.NpcResponse is not null)
                {
                    if (HasNpcResponse(conversationScript._conversationStarter.NpcResponse, npcResponse))
                    {
                        return conversationScript;
                    }
                }
            }

            Debug.LogError($"Could not find conversation script with npc response {npcResponse.name}!");
            return null;
        }

        private static bool HasNpcResponse(NpcResponse npcResponse, NpcResponse npcResponseToFind)
        {
            if (npcResponse == npcResponseToFind ||
                npcResponse.NpcResponseName == npcResponseToFind.NpcResponseName)
            {
                return true;
            }

            if (npcResponse.NextNpcResponse is null)
            {
                return false;
            }

            return HasNpcResponse(npcResponse.NextNpcResponse, npcResponseToFind);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            TryTriggerConversation(other.gameObject);
        }

        private void TryTriggerConversation(GameObject collidingObject)
        {
            if (PlayerDialogueableScript.Instance is null)
            {
                return;
            }

            if (_repeatable == false && _wasExecuted)
            {
                return;
            }

            if (_isOutdated)
            {
                return;
            }

            if (collidingObject == PlayerDialogueableScript.Instance.gameObject && _conversationExecutionTrigger == ConversationExecutionTrigger.OnPlayerEnter) // Player
            {
                _isPlayerInsideTrigger = true;
                ExecuteConversation();
            }
            else if (collidingObject == CameraScript.Main.gameObject && _conversationExecutionTrigger == ConversationExecutionTrigger.OnCameraEnter) // Camera
            {
                _isPlayerInsideTrigger = true;
                ExecuteConversation();
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (PlayerDialogueableScript.Instance == null || CameraScript.Main == null)
            {
                return;
            }

            if (other.gameObject == PlayerDialogueableScript.Instance.gameObject && _conversationExecutionTrigger == ConversationExecutionTrigger.OnPlayerEnter) // Player
            {
                _isPlayerInsideTrigger = false;
            }
            else if (other.gameObject == CameraScript.Main.gameObject && _conversationExecutionTrigger == ConversationExecutionTrigger.OnCameraEnter) // Camera
            {
                _isPlayerInsideTrigger = false;
            }
        }

        private void ExecuteConversation()
        {
            foreach (int dialogueableNpcTag in _conversationStarter.GetDialogueableNpcTags())
            {
                DialogueableNpcScript dialogueableNpcScript = DialogueableNpcScript.GetWithTag(dialogueableNpcTag);
                dialogueableNpcScript.SetInConversation(true);
            }

            DialogueableNpcScript initialNpcScript =
                DialogueableNpcScript.GetWithTag(_conversationStarter.NpcResponse.DialogueableNpcTag);

            Active.Add(this);
            _conversationStarter.Execute(initialNpcScript);

            _wasExecuted = true;
        }

        public void Save()
        {
            SaveSystem.SavePrefs.SetBool("Conversation" + _conversationName + "WasExecuted", _wasExecuted,
                sceneSensitive: true);
            SaveSystem.SavePrefs.SetBool("Conversation" + _conversationName + "WasFinished", _wasFinished,
                sceneSensitive: true);
            SaveSystem.SavePrefs.SetBool("Conversation" + _conversationName + "WasFinishedForcefully",
                _wasFinishedForcefully, sceneSensitive: true);
            SaveSystem.SavePrefs.SetBool("Conversation" + _conversationName + "IsOutdated", _isOutdated,
                sceneSensitive: true);
        }

        public void Load()
        {
            _wasExecuted = SaveSystem.SavePrefs.GetBool("Conversation" + _conversationName + "WasExecuted",
                sceneSensitive: true);
            _wasFinished = SaveSystem.SavePrefs.GetBool("Conversation" + _conversationName + "WasFinished",
                sceneSensitive: true);
            _wasFinishedForcefully =
                SaveSystem.SavePrefs.GetBool("Conversation" + _conversationName + "WasFinishedForcefully",
                    sceneSensitive: true);
            _isOutdated = SaveSystem.SavePrefs.GetBool("Conversation" + _conversationName + "IsOutdated",
                sceneSensitive: true);

            if (_wasFinished)
            {
                foreach (ConversationBeaconScript conversationBeaconScript in _conversationBeacons)
                {
                    conversationBeaconScript.Deactivate();
                }
            }
        }
    }
}
