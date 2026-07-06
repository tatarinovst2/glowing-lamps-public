using Kit.Controls;
using UnityEngine;
using Kit.Lines;
using Kit.UI;
using Kit.Utility;

namespace Kit.Dialogue
{
    public class DialogueLinePresenterScript : LinePresenterScript
    {
        private float _maxHeight = 500f;

        private bool _showHistory;

        public delegate void OnDialogueLinePresenterConfigured(DialogueLinePresenterScript dialogueLinePresenterScript);
        public static event OnDialogueLinePresenterConfigured OnDialogueLinePresenterConfiguredEvent;

        private void OnDestroy()
        {
            if (DialogueSystem.CurrentDialoguePresenterScripts.Contains(this))
            {
                DialogueSystem.CurrentDialoguePresenterScripts.Remove(this);
            }
        }

        public override void Configure(Line line, Colors colors)
        {
            base.Configure(line, colors);

            OnDialogueLinePresenterConfiguredEvent?.Invoke(this);
        }

        private void ShouldSkip()
        {
            if (//DialogueSystem.Instance.LastConfiguredDialoguePresenterScript != this ||
                ChooserMenuScript.Current is not null ||
                DurationLeft <= 0f || TimeScalerScript.IsTimeSkipping)
            {
                return;
            }

            if (ControlsScript.UIControls.BindWithName("Skip").Down ||
                ControlsScript.UIControls.BindWithName("Enter").Down ||
                ControlsScript.UIControls.BindWithName("Enter 2").Down)
            {
                if (TalkingScript == null)
                {
                    Debug.LogError("No ITalkable for lineToShow!");
                    return;
                }

                if (DialogueSystem.Instance.DialoguePresenterSkipType == DialoguePresenterSkipType.TimeScaleSpeedUp)
                {
                    if (TimeScalerScript.Instance == null)
                    {
                        Debug.LogError("TimeScalerScript.Instance is null! Cannot skip time!");
                    }

                    TimeScalerScript.Instance.SkipTime(DurationLeft);
                }
                else
                {
                    float difference;

                    if (AppearingTextScript.CurrentVisibleCharactersAmount < AppearingTextScript.TextToShow.Length)
                    {
                        int charactersLeft = AppearingTextScript.TextToShow.Length - AppearingTextScript.CurrentVisibleCharactersAmount;
                        difference = charactersLeft / AppearingTextScript.CharactersShownPerSecond;
                        
                        AppearingTextScript.SkipToFull();
                        
                        SetDurationLeft(DurationLeft - difference);
                    }
                    else
                    {
                        difference = DurationLeft;
                        SetDurationLeft(0f);
                    }

                    TalkingScript.CurrentLinesWrapper.IncreaseTimeSinceStart(difference);
                }
            }
        }

        protected override void UpdateBackgroundSize()
        {
            if (GetHeight(TextMesh) > _maxHeight)
            {
                float sizeDeltaX = BorderRenderer.rectTransform.sizeDelta.x;

                BorderRenderer.rectTransform.sizeDelta = new Vector3(sizeDeltaX, _maxHeight, 1f);
                TextureRenderer.rectTransform.sizeDelta = new Vector3(sizeDeltaX, _maxHeight, 1f);
            }

            base.UpdateBackgroundSize();
        }

        protected override void Exit()
        {
            if (DialogueSystem.Instance.InDialogue && DialogueSystem.Instance.ShowDialogueHistory)
            {
                TryDecreaseAlpha();
                return;
            }

            TryDestruction();
        }

        protected override void Update()
        {
            ShouldSkip();

            base.Update();
        }
    }
}
