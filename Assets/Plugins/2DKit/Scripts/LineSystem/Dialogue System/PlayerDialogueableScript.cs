using UnityEngine;
using Kit.UI;
using Kit.Lines;

namespace Kit.Dialogue
{
    public class PlayerDialogueableScript : TalkingScript
    {
        private static PlayerDialogueableScript _instance;
        public static PlayerDialogueableScript Instance => _instance;

        [SerializeField]
        private GameObject _chooserPrefab;

        private PlayerResponse _currentPlayerResponse;
        private SpriteRenderer _spriteRenderer;

        public delegate void OnPlayerResponseEnded(PlayerResponse playerResponse);
        public event OnPlayerResponseEnded OnPlayerResponseEndedEvent;

        public delegate void OnChooserConfigured(Chooser chooser);
        public static event OnChooserConfigured OnChooserConfiguredEvent;

        private void Awake()
        {
            _instance = this;

            _spriteRenderer = GetComponent<SpriteRenderer>();
        }

        private void Start()
        {
            if (DialogueSystem.Instance is null)
            {
                Debug.LogError("PlayerDialogueableScript: DialogueSystem not found!");
            }
        }

        private void OnDestroy()
        {
            _instance = null;
        }

        public void SetChooser(Chooser chooser) // TODO: Isn't it more logical to place this in DialogueSystem?
        {
            GameObject chooserObject = UICanvasScript.CreateElement(_chooserPrefab);
            ChooserMenuScript chooserMenuScript = chooserObject.GetComponent<ChooserMenuScript>();

            chooser.Load();

            chooserMenuScript.Configure(chooser);
            OnChooserConfiguredEvent?.Invoke(chooser);
        }

        public void SetPlayerResponse(PlayerResponse playerResponse)
        {
            SayLinesWrapper(playerResponse.Lines, forDialogue: true);

            _currentPlayerResponse = playerResponse;
        }

        protected override void FinishLinesWrapper()
        {
            base.FinishLinesWrapper();

            PlayerResponse finishingPlayerResponse = _currentPlayerResponse;

            _currentPlayerResponse = null;

            if (finishingPlayerResponse != null)
            {
                DialogueSystem.Instance.EndPlayerResponse(finishingPlayerResponse);
                OnPlayerResponseEndedEvent?.Invoke(finishingPlayerResponse);
            }
        }

        public override void ResetTalking()
        {
            base.ResetTalking();

            _currentPlayerResponse = null;
        }

        protected override GameObject PresentLine(Line line, Colors colors = Colors.Gray, bool forDialogue = false)
        {
            colors = Colors.Blue;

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

        public bool IsFlipped(bool defaultDirectionIsRight = true)
        {
            if (defaultDirectionIsRight)
            {
                if (_spriteRenderer is null)
                {
                    return gameObject.transform.lossyScale.x < 0f;
                }

                return (_spriteRenderer.flipX || gameObject.transform.lossyScale.x < 0f) &&
                       ((_spriteRenderer.flipX && gameObject.transform.lossyScale.x < 0f) != true);
            }

            if (_spriteRenderer is null)
            {
                return gameObject.transform.lossyScale.x > 0f;
            }

            return (_spriteRenderer.flipX || gameObject.transform.lossyScale.x > 0f) &&
                   ((_spriteRenderer.flipX && gameObject.transform.lossyScale.x > 0f) != true);
        }
    }
}