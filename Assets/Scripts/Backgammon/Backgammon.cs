using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using Backgammon.AI;

namespace Backgammon
{
    public enum BackgammonPlayer
    {
        None = 0,
        Player = 1,
        Computer = 2
    }

    [System.Serializable]
    public class Move
    {
        private int _cellFrom;
        public int CellFrom => _cellFrom;

        private int _cellTo;
        public int CellTo => _cellTo;

        private int _moveBy;
        public int MoveBy => _moveBy;

        private float _score;
        public float Score => _score;

        public Move(int cellFrom, int moveBy, int cellTo, float score)
        {
            _cellFrom = cellFrom;
            _moveBy = moveBy;
            _cellTo = cellTo;
            _score = score;
        }
        
        public bool IsSameMove(Move otherMove) // TODO: Not sure if I would need this
        {
            return _cellFrom == otherMove.CellFrom &&
                   _cellTo == otherMove.CellTo &&
                   _moveBy == otherMove.MoveBy &&
                   Math.Abs(_score - otherMove.Score) < 0.01f;
        }

        public override string ToString()
        {
            return $"Move| CellFrom: {_cellFrom}, CellTo: {CellTo}, MoveBy: {MoveBy}, Score: {Score}";
        }
    }

    [System.Serializable]
    public class Backgammon
    {
        private Board _board;
        public Board Board => _board;

        private BackgammonAI _ai;
        public BackgammonAI AI => _ai;
        
        private List<Chip> _chips = new();
        public List<Chip> Chips => _chips;

        private Dice _dice = new Dice();
        public Dice Dice => _dice;

        private BackgammonPlayer _backgammonPlayer;
        public BackgammonPlayer BackgammonPlayer => _backgammonPlayer;
        
        // Player turn

        private bool _hasUsedAllMoves;
        public bool HasUsedAllMoves => _hasUsedAllMoves;
        
        private List<Move> _usedMoves = new();
        public List<Move> UsedMoves => _usedMoves;
        
        private List<List<Move>> _availableMoves = new();
        public List<List<Move>> AvailableMoves => _availableMoves;
        
        // AI turn;

        private List<Move> _aiMoves = new();
        public List<Move> AIMoves => _aiMoves;

        public void StartGame()
        {
            while (_dice.D1 == _dice.D2)
            {
                _dice.Throw();
            }

            if (_dice.D1 > _dice.D2)
            {
                _backgammonPlayer = BackgammonPlayer.Player;
            }
            else
            {
                _backgammonPlayer = BackgammonPlayer.Computer;
            }
        }

        public void AITurn()
        {
            _dice.Throw();
            
            _backgammonPlayer = BackgammonPlayer.Computer;
            
            Turn();
        }

        public void PlayerTurn()
        {
            _dice.Throw();
            
            _backgammonPlayer = BackgammonPlayer.Player;
            _usedMoves = new();
            
            Turn();
        }

        public void Turn()
        {
            if (_backgammonPlayer == BackgammonPlayer.Player)
            {
                _availableMoves = GetPlayerMoves(_dice);
            }
            else
            {
                _aiMoves = RunAI(_dice);
            }
        }

        public List<Move> RunAI(Dice dice)
        {
            _ai.moves = new List<int>();

            if (dice.D1 == dice.D2)
            {
                _ai.moves.Add(dice.D1);
            }
            else
            {
                if (dice.D1 > dice.D2)
                {
                    _ai.moves.Add(dice.D1);
                    _ai.moves.Add(dice.D2);
                }
                else
                {
                    _ai.moves.Add(dice.D2);
                    _ai.moves.Add(dice.D1);
                }
            }
            
            _ai.BoardPrepass(2, dice);

            Dictionary<int,BackgammonAI.MoveOption> moveOptions = new Dictionary<int,BackgammonAI.MoveOption>();
            
            _ai.GenerateMoves(1, false, 0, moveOptions);
            _ai.BoardPostpass(moveOptions);

            // Debug.Log(GetMoveOptionsRepresentation(moveOptions));
            
            return FindBestMovePath(moveOptions);
        }

        public List<List<Move>> GetPlayerMoves(Dice dice)
        {
            _ai.moves = new List<int>();

            if (dice.D1 == dice.D2)
            {
                _ai.moves.Add(dice.D1);
            }
            else
            {
                if (dice.D1 > dice.D2)
                {
                    _ai.moves.Add(dice.D1);
                    _ai.moves.Add(dice.D2);
                }
                else
                {
                    _ai.moves.Add(dice.D2);
                    _ai.moves.Add(dice.D1);
                }
            }

            _ai.BoardPrepass(1, dice);

            Dictionary<int,BackgammonAI.MoveOption> moveOptions = new Dictionary<int,BackgammonAI.MoveOption>();
            
            _ai.GenerateMoves(1, false, 0, moveOptions);
            _ai.BoardPostpass(moveOptions);

            return FindAllMoves(moveOptions);
        }
        
        public static List<List<Move>> FindAllMoves(Dictionary<int, BackgammonAI.MoveOption> moveOptions)
        {
            var allPaths = new List<List<Move>>();
            foreach (var entry in moveOptions)
            {
                TraverseAllPaths(entry.Key, entry.Value, new List<Move>(), allPaths);
            }
            return allPaths;
        }
    
        static void TraverseAllPaths(int cell, BackgammonAI.MoveOption currentOption, List<Move> currentPath, List<List<Move>> allPaths)
        {
            if (currentOption.NextMoves.Count == 0)
            {
                // If there are no further moves, add the current path as a new unique path
                if (currentPath.Count > 0) // Ensure the path is not empty
                {
                    allPaths.Add(new List<Move>(currentPath));
                }
            }
            else
            {
                foreach (var nextMove in currentOption.NextMoves)
                {
                    var newPath = new List<Move>(currentPath);
                    int move = nextMove.Value.CurrMove;
                    float score = nextMove.Value.SomeValue;
                    if (move > 0)
                    {
                        newPath.Add(new Move(cell, move, nextMove.Value.Score, score));
                    }

                    TraverseAllPaths(nextMove.Key, nextMove.Value, newPath, allPaths);
                }
            }
        }
        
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
        
        public static List<Move> FindBestMovePath(Dictionary<int, BackgammonAI.MoveOption> moveOptions)
        {
            float highestScore = float.MinValue;
            var bestPath = new List<Move>();
            foreach (var entry in moveOptions)
            {
                var currentPath = new List<Move>();
                Traverse(entry.Key, entry.Value, currentPath, ref bestPath, ref highestScore);
            }
            return bestPath;
        }
        
        static void Traverse(int cell, BackgammonAI.MoveOption currentOption, List<Move> currentPath, ref List<Move> bestPath, ref float highestScore)
        {
            if (currentOption.NextMoves.Count == 0)
            {
                float currentScore = currentPath.Sum(p => p.Score);
                if (currentScore > highestScore)
                {
                    highestScore = currentScore;
                    bestPath = new List<Move>(currentPath);
                }
            }
            else
            {
                foreach (var nextMove in currentOption.NextMoves)
                {
                    var newPath = new List<Move>(currentPath);
                    int move = nextMove.Value.CurrMove;// == 0 ? nextMove.Key : nextMove.Value.CurrMove;
                    // int score = nextMove.Value.Score;
                    float score = nextMove.Value.SomeValue;
                    if (move > 0)
                    {
                        newPath.Add(new Move(cell, move, nextMove.Value.Score, score));
                    }

                    Traverse(nextMove.Key, nextMove.Value, newPath, ref bestPath, ref highestScore);
                }
            }
        }

        public Backgammon(BackgammonAILevel backgammonAILevel = BackgammonAILevel.Master)
        {
            _board = new Board();
            _ai = new BackgammonAI(_board, (float)backgammonAILevel);

            for (int i = 0; i < 30; i++)
            {
                Chip chip = new Chip();

                if (i < 15)
                {
                    chip.Player = 1;
                    _ai.Move(chip, 0);
                }
                else
                {
                    chip.Player = 2;
                    _ai.Move(chip, 12);
                }

                _chips.Add(chip);
            }
        }
    }
}
