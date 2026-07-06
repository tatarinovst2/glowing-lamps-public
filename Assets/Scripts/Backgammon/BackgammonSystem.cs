using System.Collections;
using System.Text.RegularExpressions;
using Kit.Dialogue;
using Kit.Items;
using Kit.Lines;
using Kit.Messages;
using Kit.UI;
using UnityEngine;

namespace Backgammon
{
    public class BackgammonSystem : MonoBehaviour
    {
        private static BackgammonSystem _instance;
        public static BackgammonSystem Instance => _instance;

        [SerializeField]
        private DialogueStarter _backgammonDialogueStarter;

        private BackgammonOpponentScript _currentBackgammonOpponentScript;
        private int _currentBet;
        private bool _withCards;

        private string _currentGameTag;

        public delegate void OnGameEnded(BackgammonPlayer winner, BackgammonOpponentScript backgammonOpponentScript, int bet, string gameTag);
        public static event OnGameEnded OnGameEndedEvent;

        private void Awake()
        {
            _instance = this;
        }

        private void Start()
        {
            TalkingScript.OnLinesWrapperEndedEvent += LinesWrapperHasEnded;
            DialogueSystem.OnPlayerResponseHasBeenChosenEvent += PlayerResponseHasBeenHasBeenChosen;
            DialogueSystem.OnDialogueDidExitEvent += DialogueHasExited;
            PlayerDialogueableScript.OnChooserConfiguredEvent += ChooserHasBeenConfigured;
            UIBackgammonExitMenuScript.BackgammonExitFromMenuEvent += OnBackgammonExitFromMenu;
        }

        private void OnDestroy()
        {
            _instance = null;

            TalkingScript.OnLinesWrapperEndedEvent -= LinesWrapperHasEnded;
            DialogueSystem.OnPlayerResponseHasBeenChosenEvent -= PlayerResponseHasBeenHasBeenChosen;
            DialogueSystem.OnDialogueDidExitEvent -= DialogueHasExited;
            PlayerDialogueableScript.OnChooserConfiguredEvent -= ChooserHasBeenConfigured;
            UIBackgammonExitMenuScript.BackgammonExitFromMenuEvent -= OnBackgammonExitFromMenu;
        }

        private void LinesWrapperHasEnded(LinesWrapper linesWrapper, TalkingScript talkingScript)
        {
            if (linesWrapper.LastLineName() == "") // Пусть будет два выбора: с картами ли и ставка какая
            {
                if (_currentBackgammonOpponentScript != null)
                {
                    // _currentBackgammonOpponentScript.BackgammonGameOver(_currentBet);
                }
            }
        }

        private void PlayerResponseHasBeenHasBeenChosen(PlayerResponse playerResponse)
        {
            string responseName = playerResponse.PlayerResponseName;
    
            if (responseName == "backgammon_setup_player_with_cards_response")
            {
                _withCards = true;
            }
            else if (responseName == "backgammon_setup_player_without_cards_response")
            {
                _withCards = false;
            }
            else if (responseName == "backgammon_setup_player_bet_no_response")
            {
                _currentBet = 0;
            }
            else
            {
                Match match = Regex.Match(responseName, @"backgammon_setup_player_bet_(\d+)_response");

                if (match.Success && int.TryParse(match.Groups[1].Value, out int betAmount))
                {
                    _currentBet = betAmount;
                }
            }
        }

        private void ChooserHasBeenConfigured(Chooser chooser)
        {
            if (chooser.ChooserName == "backgammon_setup_bet_chooser")
            {
                // Limit the playerResponses to how much money the bot has

                if (_currentBackgammonOpponentScript != null)
                {
                    foreach (PlayerResponse playerResponse in chooser.PlayerResponses)
                    {
                        Match match = Regex.Match(playerResponse.PlayerResponseName, @"backgammon_setup_player_bet_(\d+)_response");

                        if (match.Success && int.TryParse(match.Groups[1].Value, out int betAmount))
                        {
                            BotInventoryScript botInventoryScript = _currentBackgammonOpponentScript.GetComponent<BotInventoryScript>();

                            if (botInventoryScript != null)
                            {
                                int botMoney = botInventoryScript.ReturnItemAmount(ItemType.Money);

                                playerResponse.SetHidden(botMoney < betAmount);
                            }
                        }
                    }
                }
            }
        }

        private void DialogueHasExited(DialogueStarter dialogueStarter, ScriptableObject lastNode, bool force = false)
        {
            if (dialogueStarter == _backgammonDialogueStarter)
            {
                if (_withCards)
                {
                    Debug.LogError("With cards not yet implemented");
                    // _currentBackgammonOpponentScript.SetupBackgammon(_currentBet, true);
                }
                else
                {
                    NewGame(_currentBackgammonOpponentScript, _currentBet);
                }
            }
        }

        public void StartSetUp(DialogueableNpcScript dialogueableNpcScript)
        {
            _backgammonDialogueStarter.Execute(dialogueableNpcScript);

            if (dialogueableNpcScript.TryGetComponent(out BackgammonOpponentScript backgammonOpponentScript))
            {
                _currentBackgammonOpponentScript = backgammonOpponentScript;
            }
        }

        public void NewGame(BackgammonOpponentScript backgammonOpponentScript, int bet = 0, string gameTag = "")
        {
            _currentBackgammonOpponentScript = backgammonOpponentScript;
            _currentBet = bet;
            _currentGameTag = gameTag;

            UIScript.Instance.ActivateUIMode("Backgammon");
            UIBackgammonModeScript uiBackgammonModeScript = UIScript.Instance.CurrentUIModeScript as UIBackgammonModeScript;

            if (uiBackgammonModeScript == null)
            {
                Debug.LogError("UIBackgammonModeScript not found");
                return;
            }

            UIBackgammonScript uiBackgammonScript = uiBackgammonModeScript.UIBackgammonScript;
            uiBackgammonScript.NewGame(backgammonOpponentScript);
        }

        public void OnGameEnd(BackgammonPlayer winner)
        {
            if (winner == BackgammonPlayer.Player)
            {
                MessageSystem.Instance.ShowMessage(MessageSystem.Instance.GetMessage("backgammon_player_win"));
            }
            else
            {
                MessageSystem.Instance.ShowMessage(MessageSystem.Instance.GetMessage("backgammon_ai_win"));
            }

            StartCoroutine(EndGameCoroutine(winner));
        }

        private void OnBackgammonExitFromMenu()
        {
            MessageSystem.Instance.ShowMessage(MessageSystem.Instance.GetMessage("backgammon_ai_win"));
            StartCoroutine(EndGameCoroutine(BackgammonPlayer.Computer));
        }

        private IEnumerator EndGameCoroutine(BackgammonPlayer winner)
        {
            yield return new WaitForSecondsRealtime(1f);

            UIScript.Instance.DeactivateUIMode("Backgammon");

            OnGameEndedEvent?.Invoke(winner, _currentBackgammonOpponentScript, _currentBet, _currentGameTag);

            if (_currentBet == 0)
            {
                yield break;
            }

            BotInventoryScript botInventoryScript = _currentBackgammonOpponentScript.GetComponent<BotInventoryScript>();

            if (winner == BackgammonPlayer.Player)
            {
                if (botInventoryScript != null)
                {
                    botInventoryScript.TryUseItem(ItemType.Money, _currentBet);
                }

                ItemSystem.Instance.TryAddItem(ItemType.Money, _currentBet);
            }
            else if (winner == BackgammonPlayer.Computer)
            {
                if (botInventoryScript != null)
                {
                    botInventoryScript.TryAddItem(ItemType.Money, _currentBet);
                }

                ItemSystem.Instance.TryUseItem(ItemType.Money, _currentBet);
            }
        }
    }
}
