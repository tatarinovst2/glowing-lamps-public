using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using Backgammon.AI;
using Kit.Lines;
using Kit.Messages;
using Kit.UI;
using UnityEngine.UI;

namespace Backgammon
{
    public class UIBackgammonScript : UIButtonPresenterListScript
    {
        [Header("Main variables")]
        [SerializeField]
        private UIDiceScript _playerUIDice1Script;
        [SerializeField]
        private UIDiceScript _playerUIDice2Script;
        [SerializeField]
        private UIDiceScript _aiUIDice1Script;
        [SerializeField]
        private UIDiceScript _aiUIDice2Script;

        [SerializeField]
        private GameObject _whiteChipPrefab;
        [SerializeField]
        private GameObject _blackChipPrefab;
        [SerializeField]
        private float _chipMovementDuration;

        private Backgammon _backgammon;

        private List<UICellScript> _uiCellScripts = new();

        private int? _takenCell; // The cell with the selected chip to move
        private List<int> _takeableCells = new(); // The cells from which the player can take chips
        private List<int> _placeableCells = new(); // The cells to which the player can move the selected chip

        [SerializeField]
        private Image _opponentPortrait;

        [SerializeField]
        private AudioSource _throwDiceAudioSource;
        [SerializeField]
        private AudioSource _moveDoneAudioSource;

        [SerializeField]
        private Line _playerLine;
        [SerializeField]
        private Line _aiLine;

        public delegate void OnNewTurn(BackgammonPlayer backgammonPlayer);
        public static event OnNewTurn OnNewTurnEvent;

        protected override void Start()
        {
            base.Start();

            if (UIButtonScripts.TrueForAll(uiButtonScript => uiButtonScript is UICellScript) == false)
            {
                Debug.LogError("UIButtonPresenterListScript - all buttons must be of type UICellScript");
            }

            _uiCellScripts = UIButtonScripts.Cast<UICellScript>().ToList();

            Dice.OnDiceThrownEvent += OnDiceThrown;
        }

        private void OnDestroy()
        {
            Dice.OnDiceThrownEvent -= OnDiceThrown;
        }

        public void NewGame(BackgammonOpponentScript backgammonOpponentScript = null)
        {
            StopAllCoroutines();

            if (backgammonOpponentScript != null)
            {
                _opponentPortrait.sprite = backgammonOpponentScript.Portrait;
            }

            BackgammonAILevel backgammonAILevel = backgammonOpponentScript != null ? backgammonOpponentScript.BackgammonAILevel : BackgammonAILevel.Master;

            _backgammon = new Backgammon(backgammonAILevel: backgammonAILevel);

            if (_uiCellScripts.Count == 0)
            {
                _uiCellScripts = UIButtonScripts.Cast<UICellScript>().ToList();
            }

            // Clear all chips

            foreach (UICellScript uiCellScript in _uiCellScripts)
            {
                for (int i = uiCellScript.UIChipScripts.Count - 1; i >= 0; i--)
                {
                    UIChipScript uiChipScript = uiCellScript.UIChipScripts[i];

                    uiCellScript.UIChipScripts.Remove(uiChipScript);

                    Destroy(uiChipScript.gameObject);
                }
            }

            // Initialize the chips

            for (int i = 0; i < 15; i++)
            {
                UICellScript whitesStartCell = _uiCellScripts[0];
                
                GameObject whiteChip = UICanvasScript.CreateElement(_whiteChipPrefab, transform, localPosition: whitesStartCell.GetNewCheckerPosition(startCell: true), resetScale: true);
                
                UIChipScript uiChipScript = whiteChip.GetComponent<UIChipScript>();
                whitesStartCell.UIChipScripts.Add(uiChipScript);
            }
            
            for (int i = 0; i < 15; i++)
            {
                UICellScript blacksStartCell = _uiCellScripts[12];
                
                GameObject blackChip = UICanvasScript.CreateElement(_blackChipPrefab, transform, localPosition: blacksStartCell.GetNewCheckerPosition(startCell: true), resetScale: true);

                UIChipScript uiChipScript = blackChip.GetComponent<UIChipScript>();
                blacksStartCell.UIChipScripts.Add(uiChipScript);
            }

            GameStart();

            OnNewGame();
        }

        private void GameStart()
        {
            // Throw dice

            _backgammon.StartGame();

            _playerUIDice1Script.ShowNumber(_backgammon.Dice.D1);
            _aiUIDice1Script.ShowNumber(_backgammon.Dice.D2);

            _playerUIDice2Script.Hide();
            _aiUIDice2Script.Hide();

            if (_backgammon.BackgammonPlayer == BackgammonPlayer.Player)
            {
                MessageSystem.Instance.ShowMessage(MessageSystem.Instance.GetMessage("first_turn"), endTextData: _playerLine.TextData);
            }
            else
            {
                MessageSystem.Instance.ShowMessage(MessageSystem.Instance.GetMessage("first_turn"), endTextData: _aiLine.TextData);
            }

            //

            if (_backgammon.BackgammonPlayer == BackgammonPlayer.Computer)
            {
                StartCoroutine(AITurnCoroutine());
            }
            else
            {
                StartCoroutine(PlayerTurnCoroutine());
            }
        }

        private void OnNewGame()
        {
            foreach (LinePresenterScript linePresenterScript in LinePresenterScript.CurrentLinePresenterScripts)
            {
                linePresenterScript.ForceHide();
            }
        }

        private IEnumerator AITurnCoroutine()
        {
            UpdateCellActivity();
            
            _backgammon.AITurn();
            
            _aiUIDice1Script.ShowNumber(_backgammon.Dice.D1);
            _aiUIDice2Script.ShowNumber(_backgammon.Dice.D2);

            _playerUIDice1Script.Hide();
            _playerUIDice2Script.Hide();

            OnNewTurnEvent?.Invoke(_backgammon.BackgammonPlayer);
            
            yield return new WaitForSecondsRealtime(1f);
            
            StartCoroutine(ProcessAITurnCoroutine());
        }

        private IEnumerator PlayerTurnCoroutine()
        {
            _backgammon.PlayerTurn();
            
            _aiUIDice1Script.Hide();
            _aiUIDice2Script.Hide();

            _playerUIDice1Script.ShowNumber(_backgammon.Dice.D1);
            _playerUIDice2Script.ShowNumber(_backgammon.Dice.D2);

            OnNewTurnEvent?.Invoke(_backgammon.BackgammonPlayer);

            yield return new WaitForSecondsRealtime(1f);
            
            UpdateCellActivity();

            if (GetCurrentAvailablePlayerMoves().Count == 0)
            {
                MessageSystem.Instance.ShowMessage(MessageSystem.Instance.GetMessage("backgammon_no_available_moves"));

                yield return new WaitForSecondsRealtime(1f);

                StartCoroutine(AITurnCoroutine());
            }
        }

        private void OnDiceThrown(Dice dice)
        {
            if (_throwDiceAudioSource != null)
            {
                _throwDiceAudioSource.Play();
            }
        }

        protected override void UpdateStates()
        {
            // Clear

            for (int i = 0; i < _uiCellScripts.Count; i++)
            {
                _uiCellScripts[i].SetState(ButtonPresenterState.Disabled);
            }

            if (_backgammon.BackgammonPlayer != BackgammonPlayer.Player)
            {
                return;
            }

            // Set state

            for (int i = 0; i < _uiCellScripts.Count; i++)
            {
                if (ChosenElementNumber == i)
                {
                    if (_takenCell == null)
                    {
                        _uiCellScripts[i].SetState(ButtonPresenterState.PrimaryChosen);
                    }
                    else if (_takenCell == i)
                    {
                        _uiCellScripts[i].SetState(ButtonPresenterState.SecondaryChosen);
                    }
                    else
                    {
                        _uiCellScripts[i].SetState(ButtonPresenterState.PrimaryChosen);
                    }

                    continue;
                }

                if (_takenCell != null)
                {
                    if (i == _takenCell.Value)
                    {
                        _uiCellScripts[i].SetState(ButtonPresenterState.Secondary);
                    }
                    else if (_placeableCells.Contains(i))
                    {
                        _uiCellScripts[i].SetState(ButtonPresenterState.Primary);
                    }
                }

                if (_takenCell == null)
                {
                    if (_takeableCells.Contains(i))
                    {
                        _uiCellScripts[i].SetState(ButtonPresenterState.Primary);
                    }
                }
            }
        }

        protected override void Action(int buttonNumber)
        {
            if (buttonNumber >= _uiCellScripts.Count || buttonNumber >= _uiCellScripts.Count)
            {
                Debug.LogError("Action() - error - smth wrong with _uiCellScripts");
            }

            if (ButtonAction != null)
            {
                UIAudioSource.Instance.Play(ButtonAction);
            }

            if (_backgammon.BackgammonPlayer == BackgammonPlayer.Computer)
            {
                return;
            }

            if (_takeableCells.Contains(buttonNumber))
            {
                _takenCell = buttonNumber;Debug.Log("CHOSEN");

                UpdateCellActivity();
            }
            else if (_placeableCells.Contains(buttonNumber))
            {
                Move move = null;

                foreach (Move availableMove in GetCurrentAvailablePlayerMoves())
                {
                    if (availableMove.CellFrom == _takenCell && availableMove.CellTo == buttonNumber)
                    {
                        move = availableMove;
                    }
                }

                if (move == null)
                {
                    Debug.LogError("Player's move was not found in current available moves!");
                    return;
                }

                _takenCell = null;

                StartCoroutine(ProcessPlayerMoveCoroutine(move));
            }
            else if (_takenCell == buttonNumber)
            {
                _takenCell = null;

                UpdateCellActivity();
            }
        }

        private void ResetCellActivity()
        {
            _takeableCells = new();
            _placeableCells = new();
        }

        private void UpdateCellActivity()
        {
            ResetCellActivity();

            for (int i = 0; i < _uiCellScripts.Count; i++)
            {
                foreach (Move move in GetCurrentAvailablePlayerMoves())
                {
                    if (_backgammon.BackgammonPlayer == BackgammonPlayer.Computer)
                    {
                        continue;
                    }

                    if (_takenCell == null && move.CellFrom == i)
                    {
                        _takeableCells.Add(i);
                    }
                    else if (_takenCell != null && move.CellFrom == _takenCell && move.CellTo == i)
                    {
                        _placeableCells.Add(i);
                    }
                }
            }
        }

        private List<Move> GetCurrentAvailablePlayerMoves()
        {
            bool StartsWith(List<Move> list, List<Move> start)
            {
                if (list.Count < start.Count)
                {
                    return false;
                }

                for (int i = 0; i < start.Count; i++)
                {
                    if (!list[i].Equals(start[i]))
                    {
                        return false;
                    }
                }

                return true;
            }
            
            if (_backgammon.BackgammonPlayer != BackgammonPlayer.Player)
            {
                return new List<Move>();
            }

            List<Move> availableMoves = new();

            if (_backgammon.UsedMoves.Count == 0)
            {
                foreach (List<Move> move in _backgammon.AvailableMoves)
                {
                    availableMoves.Add(move[0]);
                }
            }
            else
            {
                // Check for sequences that start with the same moves as UsedMoves
                foreach (List<Move> moves in _backgammon.AvailableMoves)
                {
                    if (StartsWith(moves, _backgammon.UsedMoves))
                    {
                        // Get the first move after the used moves, if it exists
                        if (_backgammon.UsedMoves.Count < moves.Count)
                        {
                            availableMoves.Add(moves[_backgammon.UsedMoves.Count]);
                        }
                    }
                }
            }

            return availableMoves;
        }

        public void ForceGameEnd(BackgammonPlayer winner)
        {
            BackgammonSystem.Instance.OnGameEnd(winner);
        }

        private bool CheckGameEnd()
        {
            Cell throwingPlayerCell = _backgammon.Board.A[24];
            Cell throwingAICell = _backgammon.Board.A[25];

            if (throwingPlayerCell.Chips >= 15)
            {
                BackgammonSystem.Instance.OnGameEnd(BackgammonPlayer.Player);
                return true;
            }

            if (throwingAICell.Chips >= 15)
            {
                BackgammonSystem.Instance.OnGameEnd(BackgammonPlayer.Computer);
                return true;
            }

            return false;
        }

        public override void Quit()
        {
            SetControlsAreFrozen(ControlsFreezeType.All);

            GameObject exitMenuObject = UICanvasScript.CreateElement("UI/Menu/PopUps/BackgammonExitMenu", zPosition: 6f);

            ChildMenuScript = exitMenuObject.GetComponent<UIBackgammonExitMenuScript>();
            exitMenuObject.GetComponent<UIBackgammonExitMenuScript>().ParentMenuScript = this;
        }

        protected override void Update()
        {
            base.Update();

            // if (Keyboard.current.digit0Key.wasReleasedThisFrame)
            // {
            //     NewGame();
            // }
            // else if (Keyboard.current.digit1Key.wasReleasedThisFrame)
            // {
            //     NewGame(backgammonAILevel: BackgammonAILevel.Advanced);
            // }
            // else if (Keyboard.current.digit2Key.wasReleasedThisFrame)
            // {
            //     NewGame(backgammonAILevel: BackgammonAILevel.Proficient);
            // }
            // else if (Keyboard.current.digit3Key.wasReleasedThisFrame)
            // {
            //     NewGame(backgammonAILevel: BackgammonAILevel.Novice);
            // }
            // else if (Keyboard.current.digit4Key.wasReleasedThisFrame)
            // {
            //     NewGame(backgammonAILevel: BackgammonAILevel.Beginner);
            // }
        }

        private IEnumerator ProcessAITurnCoroutine()
        {
            Debug.Log("--------PROCESSAITURNCOROUTINE--------");
            Debug.Log(string.Join("\n", _backgammon.AIMoves));
            
            UpdateCellActivity();
            
            foreach (Move move in _backgammon.AIMoves)
            {
                Debug.Log("AI MOVE");
                Debug.Log(move);
                
                if (_backgammon.Board.A[move.CellFrom].Top.Count == 0)
                {
                    Debug.LogError($"Cell {move.CellFrom} has no chips!");
                    Debug.LogError($"The board: {_backgammon.Board}");
                }

                Chip chipToMove = _backgammon.Board.A[move.CellFrom].Top.Peek();

                UICellScript uiCellFromScript = _uiCellScripts[move.CellFrom];
                UICellScript uiCellToScript = _uiCellScripts[move.CellTo];

                UIChipScript uiChipScript = uiCellFromScript.UIChipScripts[^1];

                yield return StartCoroutine(MoveCoroutine(uiChipScript, uiCellToScript, uiCellFromScript: uiCellFromScript));

                _backgammon.AI.Move(chipToMove, move.CellTo, true);
                _moveDoneAudioSource.Play();

                Debug.Log(_backgammon.Board);
            }

            if (CheckGameEnd() == false)
            {
                StartCoroutine(PlayerTurnCoroutine());
            }
        }

        private IEnumerator ProcessPlayerMoveCoroutine(Move move)
        {
            ResetCellActivity();
            
            Debug.Log("--------PROCESSPLAYERMOVECOROUTINE--------");
            Debug.Log($"Player's move: {move}");

            if (_backgammon.Board.A[move.CellFrom].Top.Count == 0)
            {
                Debug.LogError($"Cell {move.CellFrom} has no chips!");
                Debug.LogError($"The board: {_backgammon.Board}");
            }

            Chip chipToMove = _backgammon.Board.A[move.CellFrom].Top.Peek();

            UICellScript uiCellFromScript = _uiCellScripts[move.CellFrom];
            UICellScript uiCellToScript = _uiCellScripts[move.CellTo];

            UIChipScript uiChipScript = uiCellFromScript.UIChipScripts[^1];

            yield return StartCoroutine(MoveCoroutine(uiChipScript, uiCellToScript, uiCellFromScript: uiCellFromScript));

            _backgammon.AI.Move(chipToMove, move.CellTo, true);
            _moveDoneAudioSource.Play();
            _backgammon.UsedMoves.Add(move);

            Debug.Log(_backgammon.Board);

            UpdateCellActivity();

            if (GetCurrentAvailablePlayerMoves().Count == 0)
            {
                if (CheckGameEnd() == false)
                {
                    StartCoroutine(AITurnCoroutine());
                }
            }
        }

        public IEnumerator MoveCoroutine(UIChipScript uiChipScript, UICellScript uiCellToScript,
            UICellScript uiCellFromScript = null)
        {
            Debug.Log("--------MOVECOROUTINE--------");
            if (uiCellFromScript != null)
            {
                Debug.Log($"Moving {uiChipScript.gameObject.name} from {uiCellFromScript.gameObject.name} to {uiCellToScript.gameObject.name}");
                Vector2 startPosition = uiCellFromScript.UIChipScripts.Last().RectTransform.anchoredPosition;

                float timeSinceStartedMovingChip = 0f;

                AnimationCurve curve = AnimationCurve.EaseInOut(0, 0, 1, 1);

                while (timeSinceStartedMovingChip < _chipMovementDuration)
                {
                    timeSinceStartedMovingChip += Time.unscaledDeltaTime;
                    float t = curve.Evaluate(timeSinceStartedMovingChip / _chipMovementDuration);

                    uiChipScript.RectTransform.anchoredPosition = Vector2.Lerp(startPosition,
                        uiCellToScript.GetNewCheckerPosition(), t);
                    yield return null;
                }
            }
            else
            {
                uiChipScript.RectTransform.anchoredPosition = uiCellToScript.GetNewCheckerPosition();
            }

            if (uiCellFromScript != null)
            {
                uiCellFromScript.UIChipScripts.Remove(uiChipScript);
            }

            uiCellToScript.UIChipScripts.Add(uiChipScript);
        }

        // =====

        static string GetMoveOptionsRepresentation(Dictionary<int, BackgammonAI.MoveOption> moveOptions, int level = 0)
        {
            StringBuilder sb = new StringBuilder();
            string indent = new String('\t', level);

            foreach (var moveOption in moveOptions)
            {
                sb.AppendLine($"{indent}Key: {moveOption.Key}");
                sb.AppendLine($"{indent}\tCurrMove: {moveOption.Value.CurrMove}");
                sb.AppendLine($"{indent}\tScore: {moveOption.Value.Score}");
                sb.AppendLine($"{indent}\tSomeValue: {moveOption.Value.SomeValue}");

                if (moveOption.Value.NextMoves.Count > 0)
                {
                    sb.AppendLine($"{indent}\tNextMoves: ");
                    sb.Append(GetMoveOptionsRepresentation(moveOption.Value.NextMoves, level + 2));
                }
            }

            return sb.ToString();
        }
    }
}
