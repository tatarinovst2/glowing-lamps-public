using System;
using System.Collections.Generic;
using Kit.Camera;
using UnityEngine;
using Kit.Saving;
using Kit.Lines;
using Random = UnityEngine.Random;

namespace Kit.Dialogue
{
    public class DialogueableNpcScript : TalkingScript, ISaveable
    {
        [SerializeField]
        private int _dialogueableTag;
        public int DialogueableTag => _dialogueableTag;

        [SerializeField]
        private TalkToLinePack _talkToLinePack;
        public TalkToLinePack TalkToLinePack => _talkToLinePack;

        private NpcResponse _currentNpcResponse;

        public static Dictionary<int, DialogueableNpcScript> AllDialogueableNpcScripts = new();
        public static List<DialogueableNpcScript> ActiveDialogueableNpcScripts = new();

        private bool _inDialogue;
        public bool InDialogue => _inDialogue;

        private bool _inConversation;
        public bool InConversation => _inConversation;

        [SerializeField]
        private bool _isTalkingToDisabled;
        public bool IsTalkingToDisabled => _isTalkingToDisabled;

        public delegate void OnInConversationSetDelegate(bool inConversation);
        public event OnInConversationSetDelegate OnInConversationSetEvent;

        public void SetInDialogue(bool inDialogue)
        {
            _inDialogue = inDialogue;
            ClearLinePresenters();
        }

        public void SetInConversation(bool inConversation)
        {
            _inConversation = inConversation;
            OnInConversationSetEvent?.Invoke(inConversation);
            ClearLinePresenters();
        }

        public void SetIsTalkingToDisabled(bool isTalkingToEnabled)
        {
            _isTalkingToDisabled = isTalkingToEnabled;
        }

        protected virtual void Awake()
        {
            if (_dialogueableTag == 0)
            {
                Debug.LogError("DialogueableTag is 0. Incorrect behaviour may occur.");
                return;
            }

            AllDialogueableNpcScripts.Add(_dialogueableTag, this);
        }

        protected virtual void Start()
        {
            if (_talkToLinePack.IntroductoryDialogueStarter != null &&
                _talkToLinePack.IntroductoryDialogueStarter.CanBeRepeatedlyExecuted)
            {
                Debug.LogError(
                    "DialogueableNpcScript - Start() - IntroductoryDialogueStarter cannot be repeatedly executed. " +
                    "This may cause issues. Please set CanBeRepeatedlyExecuted to false in the DialogueStarter for " +
                    _talkToLinePack.IntroductoryDialogueStarter.DialogueStarterName);
            }
        }

        protected virtual void OnDestroy()
        {
            if (_dialogueableTag == 0)
            {
                return;
            }

            AllDialogueableNpcScripts.Remove(_dialogueableTag);
        }

        private void OnEnable()
        {
            ActiveDialogueableNpcScripts.Add(this);
        }

        private void OnDisable()
        {
            ActiveDialogueableNpcScripts.Remove(this);
        }

        public static DialogueableNpcScript GetWithTag(int tag)
        {
            if (AllDialogueableNpcScripts.TryGetValue(tag, out DialogueableNpcScript dialogueableNpcScript))
            {
                return dialogueableNpcScript;
            }

            Debug.LogError($"DialogueableNpcScript with tag {tag} not found.");
            return null;
        }

        public void SetNpcResponse(NpcResponse npcResponse, bool forDialogue = true)
        {
            if (IsTalking)
            {
                Debug.LogWarning("DialogueableNpc is already talking, but trying to set botResponse. " +
                          "Are you setting a new response on the same bot?");
            }

            if (npcResponse.NpcResponseOrigin == NpcResponseOrigin.Dialogue)
            {
                DialogueSystem.Instance.UpdateMainBotScriptInDialogue(this);

                if (this is CallerNpcScript)
                {
                    CallerNpcScript.Instance.gameObject.SetActive(true);
                }
            }

            SayLinesWrapper(npcResponse.Lines, forDialogue: forDialogue);
            _currentNpcResponse = npcResponse;
        }

        protected override void FinishLinesWrapper()
        {
            base.FinishLinesWrapper();

            if (_currentNpcResponse)
            {
                NpcResponse finishingNpcResponse = _currentNpcResponse;

                _currentNpcResponse = null;

                if (finishingNpcResponse.NpcResponseOrigin == NpcResponseOrigin.Conversation)
                {
                    ConversationScript.EndNpcResponseStatic(finishingNpcResponse);
                }
                else
                {
                    DialogueSystem.Instance.EndNpcResponse(finishingNpcResponse);
                }
            }
        }

        public override void ResetTalking()
        {
            base.ResetTalking();

            _currentNpcResponse = null;
        }

        protected override GameObject PresentLine(Line line, Colors colors = Colors.Gray, bool forDialogue = false)
        {
            // If the dialogue presenter already exists, configure it with the new line
        
            // TODO: Check if this is necessary
            if (forDialogue)
            {
                foreach (DialogueLinePresenterScript dialoguePresenterScript in DialogueSystem
                             .CurrentDialoguePresenterScripts)
                {
                    if (dialoguePresenterScript.TalkingScript == this)
                    {
                        line.TalkingScript = this;
                        RaiseOnLineReceivedEvent(line);
                        dialoguePresenterScript.Configure(line, colors);
                        return dialoguePresenterScript.gameObject;
                    }
                }
            }

            return base.PresentLine(line, colors, forDialogue);
        }

        public bool CanTalk()
        {
            if (enabled == false || gameObject.activeInHierarchy == false)
            {
                return false;
            }

            if (_isTalkingToDisabled)
            {
                return false;
            }

            // if (IsTalking)
            // {
            //     return false;
            // }

            if (InDialogue)// || InConversation)
            {
                return false;
            }

            bool noLines = _talkToLinePack.GeneralTalkToLines.Count == 0 &&
                           _talkToLinePack.OneTimeTalkToLines.Count == 0;

            bool hasAnyStarter = _talkToLinePack.IntroductoryDialogueStarter != null ||
                                 _talkToLinePack.DialogueStarter != null;

            bool anyStarterExecutable = (_talkToLinePack.IntroductoryDialogueStarter?.CanBeExecuted() ?? false) ||
                                        (_talkToLinePack.DialogueStarter?.CanBeExecuted() ?? false);

            if (hasAnyStarter == false && noLines)
            {
                return false;
            }

            if (hasAnyStarter && noLines && anyStarterExecutable == false)
            {
                return false;
            }

            return true;
        }

        public bool CanTalkDialogue()
        {
            if (enabled == false || gameObject.activeInHierarchy == false)
            {
                return false;
            }

            if (_isTalkingToDisabled)
            {
                return false;
            }

            if (IsTalking)
            {
                return false;
            }

            if (InDialogue || InConversation)
            {
                return false;
            }

            bool hasAnyStarter = _talkToLinePack.IntroductoryDialogueStarter != null ||
                                 _talkToLinePack.DialogueStarter != null;

            bool anyStarterExecutable = (_talkToLinePack.IntroductoryDialogueStarter?.CanBeExecuted() ?? false) ||
                                        (_talkToLinePack.DialogueStarter?.CanBeExecuted() ?? false);

            if (hasAnyStarter == false || anyStarterExecutable == false)
            {
                return false;
            }

            return true;
        }

        public bool CanAnyStartersBeExecuted()
        {
            bool anyStarterExecutable = (_talkToLinePack.IntroductoryDialogueStarter?.CanBeExecuted() ?? false) ||
                                        (_talkToLinePack.DialogueStarter?.CanBeExecuted() ?? false);

            return anyStarterExecutable;
        }

        public void TryToTalkTo()
        {
            // ViewTowards viewTowardsThePlayer = ViewTowardsThePlayer(); // TODO: Implement this in the game
            //
            // if (viewTowardsThePlayer == ViewTowards.AttackOnSight)
            // {
            //     return;
            // }

            // Check if we can talk to the player

            if (CanTalk() == false)
            {
                return;
            }

            // Exit any conversations the bot might have at the moment

            if (InConversation)
            {
                ConversationScript currentConversationScript = null;

                foreach (ConversationScript conversationScript in ConversationScript.Active)
                {
                    if (conversationScript.ConversationStarter.GetDialogueableNpcTags().Contains(_dialogueableTag))
                    {
                        currentConversationScript = conversationScript;
                        break;
                    }
                }

                ConversationScript.ExitConversationByForce(currentConversationScript);
            }

            // Let's see if there are available dialogues. If there are, let's stick with them

            if (_talkToLinePack.IntroductoryDialogueStarter != null)
            {
                if (_talkToLinePack.IntroductoryDialogueStarter.CanBeExecuted())
                {
                    _talkToLinePack.IntroductoryDialogueStarter.Execute(this);
                    return;
                }
            }

            if (_talkToLinePack.DialogueStarter != null)
            {
                if (_talkToLinePack.DialogueStarter.CanBeExecuted())
                {
                    _talkToLinePack.DialogueStarter.Execute(this);
                    return;
                }
            }

            // Trying to set line that can be executed one time (ordered) // This executes if we found no dialogue

            foreach (LineSet lineSet in _talkToLinePack.OneTimeTalkToLines)
            {
                if (lineSet.WasExecuted == false)
                {
                    SayLinesWrapper(lineSet);
                    return;
                }
            }

            if (_talkToLinePack.GeneralTalkToLines.Count == 0)
            {
                return;
            }

            // ...multiple times (ordered)

            foreach (LineSet lineSet in _talkToLinePack.GeneralTalkToLines)
            {
                if (lineSet.WasExecuted == false)
                {
                    SayLinesWrapper(lineSet);
                    return;
                }
            }

            // Not ordered if player has listened to all of them

            int randomInt = Random.Range(0, _talkToLinePack.GeneralTalkToLines.Count);
            SayLinesWrapper(_talkToLinePack.GeneralTalkToLines[randomInt]);
        }

        private float _timeSinceLastSparkDialogueLine = 15f;

        protected virtual void TrySparkDialogue()
        {
            if (_talkToLinePack.SparkDialogueLines.Length == 0)
            {
                return;
            }

            if (CanTalkDialogue() == false)
            {
                return;
            }

            _timeSinceLastSparkDialogueLine += Time.deltaTime;

            if (DialogueSystem.Instance.InDialogue) // To prevent spamming
            {
                return;
            }

            PlayerDialogueableScript playerDialogueableScript = PlayerDialogueableScript.Instance;

            if (playerDialogueableScript == null)
            {
                return;
            }

            if (playerDialogueableScript.IsTalking)
            {
                return;
            }

            float cameraHeight = CameraScript.Main.Camera.orthographicSize * 2;

            float xDifference = playerDialogueableScript.transform.position.x - transform.position.x;
            float yDifference = playerDialogueableScript.transform.position.y - transform.position.y;

            if (xDifference > cameraHeight || xDifference < -cameraHeight ||
                yDifference > cameraHeight * 0.8f || yDifference < -cameraHeight * 0.8f)
            {
                return;
            }

            if (_timeSinceLastSparkDialogueLine < _talkToLinePack.TimeBetweenSparkDialogueLines)
            {
                return;
            }

            LayerMask layerMask = DialogueSystem.Instance.PlayerDialogueableVisibleLayerMask;

            if (Physics2D.Linecast(transform.position, playerDialogueableScript.transform.position, layerMask))
            {
                return;
            }

            Line randomLine =
                _talkToLinePack.SparkDialogueLines[Random.Range(0, _talkToLinePack.SparkDialogueLines.Length)];

            SayLinesWrapper(randomLine);
            _timeSinceLastSparkDialogueLine = 0f;
        }

        protected override void Update()
        {
            base.Update();

            TrySparkDialogue();
        }

        public void NoLoad()
        {
            if (_talkToLinePack.IntroductoryDialogueStarter)
            {
                _talkToLinePack.IntroductoryDialogueStarter.NoLoad();
            }

            if (_talkToLinePack.DialogueStarter)
            {
                _talkToLinePack.DialogueStarter.NoLoad();
            }
            
            foreach (DialogueStarter dialogueStarter in _talkToLinePack.OtherDialogueStarters)
            {
                dialogueStarter.NoLoad();
            }
        }

        public virtual void Save()
        {
            SaveSystem.SavePrefs.SetBool("DialogueableNpc" + _dialogueableTag + "IsTalkingToDisabled",
                IsTalkingToDisabled);

            if (_talkToLinePack.IntroductoryDialogueStarter)
            {
                _talkToLinePack.IntroductoryDialogueStarter.Save();
            }

            if (_talkToLinePack.DialogueStarter)
            {
                _talkToLinePack.DialogueStarter.Save();
            }

            foreach (DialogueStarter dialogueStarter in _talkToLinePack.OtherDialogueStarters)
            {
                dialogueStarter.Save();
            }
        }

        public virtual void Load()
        {
            _isTalkingToDisabled =
                SaveSystem.SavePrefs.GetBool("DialogueableNpc" + _dialogueableTag + "IsTalkingToDisabled");

            if (_talkToLinePack.IntroductoryDialogueStarter)
            {
                _talkToLinePack.IntroductoryDialogueStarter.Load();
            }

            if (_talkToLinePack.DialogueStarter)
            {
                _talkToLinePack.DialogueStarter.Load();
            }

            foreach (DialogueStarter dialogueStarter in _talkToLinePack.OtherDialogueStarters)
            {
                dialogueStarter.Load();
            }
        }
    }
}