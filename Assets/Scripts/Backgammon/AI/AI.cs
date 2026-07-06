using System;
using System.Collections.Generic;
using UnityEngine;
using Random = System.Random;

namespace Backgammon.AI
{
    [System.Serializable]
    public class Board
    {
        public List<Cell> A { get; set; } = new List<Cell>(); // Represents the board's cells

        public Board()
        {
            // Initialize the board with 26 cells, including 24 for the game and 2 for the chip-bearing-off area
            for (int i = 0; i < 26; i++)
            {
                A.Add(new Cell());
            }
        }

        public override string ToString()
        {
            string result = "";

            foreach (Cell cell in A)
            {
                result += cell.ToString() + "\n";
            }

            return result;
        }
    }

    [System.Serializable]
    public class Cell
    {
        public int Chips { get; set; } // Number of chips in the cell
        public int Player { get; set; } // Indicates which player the cell belongs to, 0 if free
        public Stack<Chip> Top { get; set; } // Stack representing the chips on this cell

        public Cell()
        {
            Top = new Stack<Chip>(); // Initialize the stack
        }

        public override string ToString()
        {
            string top = "";

            foreach (Chip chip in Top)
            {
                top += chip.ToString();
            }
            
            return $"Cell Chips: {Chips}, Player {Player}, Top: {top}";
        }
    }

    [System.Serializable]
    public class Chip
    {
        public int Player { get; set; } // Indicates which player the chip belongs to, 0 if not assigned
        public int Position { get; set; } = -1;

        public override string ToString()
        {
            return $"Chip Player: {Player} Position: {Position}";
        }
    }

    [System.Serializable]
    public class Dice
    {
        public int D1 { get; set; }
        public int D2 { get; set; }

        public delegate void OnDiceThrown(Dice dice);
        public static event OnDiceThrown OnDiceThrownEvent;

        public void Throw()
        {
            D1 = UnityEngine.Random.Range(1, 7);
            D2 = UnityEngine.Random.Range(1, 7);

            OnDiceThrownEvent?.Invoke(this);
        }

        public override string ToString()
        {
            return $"Dice {D1} {D2}";
        }
    }

    public class BackgammonAI
    {
        public int MaxChain { get; set; } = 0; // Assuming integer for chain depth

        // Assuming 'moves' is a list or collection, specific type depends on implementation
        // 'weights' could be a separate class or struct based on the provided Lua table
        public GameWeights Aw { get; set; } = new(); // Assuming GameWeights class from previous conversion
        public Board board; // Assuming a Board class exists
        
        public int[] AIaddWeights; // Assuming initialization elsewhere
        public int AIenemyTopPos;
        public int AIenemyBottomPos;
        public bool hasInHome;
        public bool gameStart;
        public List<int> AImovesBuf = new();
        public int[] AIinHome;
        public int[] AIplFirst; // Assuming initialization elsewhere
        public int[] AIplLast; // Assuming initialization elsewhere
        public bool allowTwoHead;
        public int currPlayer;

        public BackgammonAI(Board board, float rand=0f)
        {
            this.board = board;
            Aw.Rand = rand;
        }

        public bool CanPlace(int ch, int pos)
        {
            var p = board.A[pos].Player;
            // Debug.Log($"CanPlace() ch: {ch}, pos: {pos}, p: {board.A[pos].Player}, result: {p == 0 || p == ch}");
            return p == 0 || p == ch;
        }

        public int Loop(int num)
        {
            // return (num - 1) % 24;
            return (num) % 24;
        }

        public int AIloop(int pl, int i)
        {
            if (pl == 2)
            {
                if (i < 12)
                {
                    return i + 12;
                }

                return i - 12;
            }

            return i;
        }

        public bool SixInRow()
        {
            int secondPlayer = (currPlayer == 1) ? 2 : 1; // Calculate the second player based on the current player
            // if (AIplLast[secondPlayer] > 18)
            if (AIplLast[secondPlayer - 1] > 17)
                return true; // If the last relevant position for the second player is beyond 18, return true

            int count = 1;
            int prev = 0;
            // for (int i = AIplLast[secondPlayer]; i <= 24; i++)
            for (int i = AIplLast[secondPlayer - 1]; i < 24; i++)
            {
                var bb = board.A[AIloop(secondPlayer, i)];

                if (bb.Player == currPlayer)
                {
                    if (bb.Player == prev)
                    {
                        count++;
                        if (count == 6) return false;
                    }
                }
                else
                {
                    count = 1;
                }

                prev = bb.Player;
            }

            return true;
        }

        private int? throwMove;

        public bool CanThrow(int pos, int pl, int move)
        {
            bool isLast = true;
            for (int i = 1; i <= 5; i++)
            {
                if (pos - i < 0)
                {
                    Debug.Log("My code that pos - i in CanThrow is < 0");
                    return false;
                }
                if (board.A[pos - i].Player == pl)
                {
                    isLast = false;
                    break;
                }
            }

            // throwMove = pos + (pl - 1) * 12 + move + pl - 1;
            // if (isLast && throwMove > 24 + pl) // TODO: Should it be 23?
            // {
            //     throwMove = 24 + pl; // It just must be so
            // }
            //
            // if (throwMove == 24 + pl) return true;
            throwMove = pos + (pl - 1) * 12 + move + pl - 1; // -2;
            if (isLast && throwMove > 23 + pl) // TODO: Should it be 23?
            {
                throwMove = 23 + pl; // It just must be so
            }

            if (throwMove == 23 + pl) return true;
            throwMove = null;
            return false;
        }

        public float AIWeightFunc()
        {
            float score = 0;
            int prev = 0, last = 0, subhole2 = 0, holes = 0;
            int subhole = 0;
            float pair = 0f;
            int? first = null;
            int i, i2, has = 0;
            float buf;
            float chainDist = 0f;
            int lastSecondPos = 0;
            bool hasDanger = false;
            bool iWin = false;
            int secondPlayer = (currPlayer == 1) ? 2 : 1;

            var bb = board.A[AIloop(currPlayer, 1)];
            if (bb.Chips > 1) score -= Aw.HeadMul * bb.Chips * bb.Chips + Aw.Head * bb.Chips; // For taking from head

            int startChips = bb.Chips;
            int countInHome = 0;
            int secondFirst = AIplFirst[secondPlayer - 1];

            for (int k = 0; k < 24; k++)
            {
                if (k == 12) prev = 0; // Reset at midway for opponent
                i = AIloop(currPlayer, k);
                i2 = AIloop(secondPlayer, i);
                // Debug.Log($"k: {k}");
                // Debug.Log($"i: {i}");
                // string cells = "";
                // foreach (Cell cell in board.A)
                // {
                //     cells += cell.ToString();
                // }
                // Debug.Log(cells);
                bb = board.A[i];

                if (bb.Player == currPlayer)
                {
                    score += Aw.Holes * subhole * (subhole + 2);
                    subhole = 0;
                    subhole2 = 0;
                    last = k;

                    if (!first.HasValue) first = k;

                    // Main intelligence rule
                    buf = Aw.Fill + bb.Chips * Aw.Tower;

                    if (k > 11) // Chips are on the enemy base
                    {
                        score += gameStart ? Aw.OnEnemyBase * bb.Chips : Aw.OnEnemyBaseE * bb.Chips;
                    }

                    if (k < 18) // для всех фишек не дома
                    {
                        if (k == first && bb.Chips < 3)
                        {
                            buf = buf / 10;
                        }

                        if (!gameStart) buf = buf / 2;
                        if (i2 > secondFirst)
                        {
                            score = score + buf;
                        }
                        else
                        {
                            score = score + buf / 100;
                        }

                        score = score + Aw.NearHome * bb.Chips * k;
                    }
                    else
                    {
                        if (i2 > secondFirst)
                        {
                            if (gameStart) score = score + buf;
                            else score = score + buf / 10;
                        }
                        else
                        {
                            score = score + buf / 100;
                        }

                        countInHome = countInHome + bb.Chips;
                    }

                    if (gameStart)
                    {
                        score = score + Aw.FieldStart[k];
                    }
                    else
                    {
                        score = score + Aw.FieldMiddle[k];
                    }

                    if (AIaddWeights[k] > 0 && k != AIplFirst[currPlayer - 1] &&
                        (i2 > secondFirst || AIaddWeights[k] > 4)
                        // && AIplLast[currPlayer] >= k
                        &&
                        (k != 11 || (k == 11 && board.A[AIloop(currPlayer, 11)].Player == secondPlayer)))
                    {
                        // вес за закрытие опасных клеток
                        // чем больше наших фишек стоит перед опасным участком тем быстрее его нужно забить
                        score += AIaddWeights[k] * AIaddWeights[k] * (startChips > 7 ? Aw.DangerStart : Aw.DangerEnd);
                        if (AIaddWeights[k] > 3)
                        {
                            buf = 0;
                            for (int j = k + 1; j <= k + 4; j++)
                            {
                                if (j > 23) break; // TODO: Not sure if it should be 24 or 23
                                if (board.A[AIloop(currPlayer, j)].Player == secondPlayer) buf++;
                            }

                            if (buf == 4)
                            {
                                score += (float)Math.Pow(bb.Chips * 2 + AIaddWeights[k], 2) * Aw.DangerAdd;
                                hasDanger = true;
                            }
                        }
                    }
                }
                else if (bb.Player == secondPlayer)
                {
                    lastSecondPos = k;
                    if (first != null && i2 > secondFirst)
                    {
                        subhole += 1;
                    }
                }
                
                // Valuing of pairs function
                if (bb.Player == currPlayer && i2 > secondFirst /* && (hasInHome || !hasInHome && (k < 13 || k > 18)) */
                   )
                {
                    pair += 1;
                }
                else
                {
                    chainDist = pair;
                    if ((pair > 1 && gameStart) || (pair > 5 && !gameStart))
                    {
                        if (pair >= 6)
                        {
                            pair = (float)(10 + (pair - 5) / 100.0); // Ensure division results in a double
                            iWin = true;
                        }
                        else if (k > 11 && k < 19)
                        {
                            pair -= 2;
                        }

                        score += (float)(pair * pair * Aw.Pair * (20 - countInHome) * 0.05 + k * 0.002);
                        score -= (k - lastSecondPos - chainDist) * Aw.ChainDist;
                    }

                    pair = 0;
                }

                prev = bb.Player;
            } // END OF CYCLE

            chainDist = pair;
            if (pair > 1)
            {
                int k = 24; // Why???
                if (pair >= 6)
                {
                    pair = (float)(10 + (pair - 5) / 100.0); // Ensure proper floating-point division
                    iWin = true;
                }
                else if (k > 11 && k < 19)
                {
                    pair -= 2;
                }

                score += (float)(pair * pair * Aw.Pair * (20 - countInHome) * 0.05 + k * 0.002);
                score -= (k - lastSecondPos - chainDist) * Aw.ChainDist;
            }

            // Assuming AImovesBuf is a List or array and aw, ba are accessible objects or arrays with relevant fields
            // Uncomment the if condition if necessary
            // if (iWin)
            // {
            for (int j = 0; j < AImovesBuf.Count; j += 2) // Adjusted for 0-based indexing
            {
                buf = AImovesBuf[j + 1];
                i = AIloop(currPlayer, AImovesBuf[j]);
                i2 = AIloop(currPlayer, (int)buf);
                if (iWin && i < 12)
                {
                    score += (float)((i2 - i) * 0.4);
                }

                // Subtracting for moves into the home
                if (i > 17 && !gameStart)
                {
                    Debug.Log($"Casting nuf: {buf}, {(int)buf}");
                    if (!(AIloop(secondPlayer, (int)buf) > secondFirst && board.A[(int)buf].Chips == 1) || iWin)
                    {
                        score += (i2 - i) * Aw.MovInHome;
                    }
                }

                if (gameStart && i > 11)
                {
                    bool subhole1 = true; // Initially subhole, but it does not match the type, so adding a new variable
                    for (int k = i2 - 4; k <= i2 - 1; k++)
                    {
                        if (board.A[AIloop(currPlayer, k)].Player == currPlayer)
                        {
                            subhole1 = false;
                            break;
                        }
                    }

                    if (subhole1)
                    {
                        score -= 1.5f;
                    }
                }

                // Points for jumping over dangerous sections
                if (!gameStart && buf < 24 &&
                    (board.A[AImovesBuf[j]].Chips > 0 || AIloop(secondPlayer, AImovesBuf[j]) <= secondFirst) && i2 < 18)
                {
                    prev = 0;
                    pair = 0;
                    for (int k = i; k <= i2; k++)
                    {
                        var bufPlayer = board.A[AIloop(currPlayer, k)].Player;
                        if (bufPlayer == secondPlayer && prev == bufPlayer)
                        {
                            pair += 1;
                        }

                        prev = bufPlayer;
                    }

                    score += pair * pair * Aw.Pass;
                }
            }
            // }

            if (last > 17)
            {
                last = 17;
            }

            if (!hasInHome && countInHome < 15 && first.HasValue) // && last != null)
            {
                score = score + (last - (int)first) * Aw.Length;
            }

            if (hasDanger)
            {
                if (countInHome > 11) countInHome = 11;
                countInHome = countInHome / 2;
            }

            // Uncomment the following line if needed:
            // if (countInHome > 11) countInHome = 11;
            if (hasInHome)
            {
                if (gameStart) score = score + countInHome * Aw.Home;
                else score = score + countInHome * Aw.HomeMiddle;
            }
            else
            {
                score = score + countInHome * Aw.HomeEnd;
            }

            score = score + board.A[23 + currPlayer].Chips * Aw.Throw; // вес за сброшенные фишки
            if (iWin) score = score + 10000;
            if (Aw.Rand > 0)
            {
                Random rnd = new Random();
                score = (float)(score + rnd.NextDouble() * Aw.Rand);
            }

            return score;
        }

        public int InHome()
        {
            int c = 0;
            int i, j;

            // Determine the range based on the current player
            if (currPlayer == 1)
            {
                i = 18; // Adjusted for 0-based index
                j = 23;
            }
            else
            {
                i = 6; // Adjusted for 0-based index
                j = 11;
            }

            // Count chips for the current player in the home range
            for (int k = i; k <= j; k++)
            {
                var b = board.A[k];
                if (b.Player == currPlayer)
                {
                    c += b.Chips;
                }
            }

            // Add chips from the bar or the "bearing off" position, adjusting for 0-based index
            c += board.A[23 + currPlayer].Chips;

            return c;
        }

        public List<int> moves = new();
        private bool _double;
        private float AIBestScore;

        public class MoveOption
        {
            public Dictionary<int, MoveOption> NextMoves { get; set; } = new();
            public int CurrMove { get; set; }
            public int Score { get; set; }
            public float SomeValue { get; set; } // Placeholder for the fourth value in the Lua table

            public override string ToString()
            {
                return ToStringImpl(this, 0);
            }

            private string ToStringImpl(MoveOption moveOption, int level)
            {
                string indent = new String(' ', level * 4); // 4 spaces per level of indentation
                string result = $"{indent}CurrMove: {moveOption.CurrMove}, Score: {moveOption.Score}, SomeValue: {moveOption.SomeValue}\n";

                foreach (var nextMove in moveOption.NextMoves)
                {
                    result += $"{indent}NextMove Key: {nextMove.Key}\n{ToStringImpl(nextMove.Value, level + 1)}";
                }

                return result;
            }
        }

        public bool GenerateMoves(int lvl, bool head, int takenFromHead, Dictionary<int,MoveOption> ar)
        {
            Debug.Log("------GENERATEMOVES------");
            Debug.Log($"lvl: {lvl} head: {head}, takenFromHead: {takenFromHead}, currPlayer: {currPlayer} moves: {string.Join(", ", moves)}");

            bool leaf = true;
            if (lvl > MaxChain) MaxChain = lvl;
            if (lvl > 4) return true;

            for (int k = 0; k < moves.Count; k++)
            {
                int currMove = moves[k];
                if (currMove > 0)
                {
                    for (int i = 0; i < 24; i++) // Adjusted for 0-based indexing
                    {
                        var bb = board.A[i];
                        if (bb.Chips > 0) // if there are chips here
                        {
                            var ch = bb.Top.Peek();
                            var cp = ch.Player;
                            throwMove = null;
                            bool fromHead = (cp == 1 && i == 0) || (cp == 2 && i == 12); // Adjusted for 0-based indexing
                            if (cp == currPlayer // Checking moves of only the current player
                                && ((!(head && fromHead) // Exclude moves from the start if a move has already been made from the start
                                     || (allowTwoHead && takenFromHead < 2)) // Except in the special case - a double at the start of the game
                                    && ((cp == 2 && ((i < 12 && (i + currMove < 12)) || i > 11)) || (cp == 1 && i + currMove <= 23)) // Prevent moving in circles
                                || (InHome() == 15 && CanThrow(i, cp, currMove)))) // Throwing condition
                            {
                                if (Move(ch, throwMove.HasValue ? throwMove.Value : Loop(i + currMove)))
                                {
                                    Debug.Log($"Passed Ifs and Move in GenerateMoves() for move {moves[k]} from moves[{k}] for cell {i}");
                                    if (ar.ContainsKey(i) == false || ar[i] == null)
                                    {
                                        ar[i] = new MoveOption();
                                        // Debug.Log($"Created an empty MoveOption for index {i}");
                                    }

                                    int pos = ar[i].NextMoves.Count;
                                    int score = throwMove.HasValue ? throwMove.Value : Loop(i + currMove);
                                    // Debug.Log($"Added a MoveOption to ar[i]");
                                    var newMoveOption = new MoveOption
                                    {
                                        NextMoves = new Dictionary<int,MoveOption>(), CurrMove = currMove, Score = score,
                                        SomeValue = 0
                                    };
                                    ar[i].NextMoves[pos] = newMoveOption;
                                    AImovesBuf.Add(i);
                                    AImovesBuf.Add(score);
                                    leaf = false;
                                    if (!_double)
                                    {
                                        moves[k] = 0;
                                    }

                                    if (GenerateMoves(lvl + 1, head || fromHead,
                                            fromHead ? takenFromHead + 1 : takenFromHead,
                                            // newMoveOption.NextMoves)) //, currMove))
                                            ar[i].NextMoves[pos].NextMoves))
                                    {
                                        if (SixInRow())
                                        {
                                            ar[i].NextMoves[pos].SomeValue = AIWeightFunc();
                                        }
                                        else
                                        {
                                            ar[i].NextMoves.Remove(pos);
                                        }
                                    }

                                    AImovesBuf.RemoveAt(AImovesBuf.Count - 1);
                                    AImovesBuf.RemoveAt(AImovesBuf.Count - 1);

                                    if (!_double)
                                    {
                                        moves[k] = currMove;
                                    }
                                    Move(ch, i); // Revert move, assuming this resets the state
                                }
                            }
                        }
                    }
                }
            }

            return leaf;
        }
        
        public bool Move(Chip chip, int pos, bool physical = false)
        {
            if (physical) Debug.Log("--------MOVE--------");
            
            if (chip == null)
            {
                Console.WriteLine("moveChip error: chip is nil");
                return false;
            }

            if (pos == chip.Position)
            {
                Debug.Log($"Move() chip: {chip}, pos: {pos}" + "Move() - can't same position");
                return false;
            }

            var boardCells = board.A; // Assuming board has a Cells property representing 'ba'

            if (CanPlace(chip.Player, pos)) // Assuming CanPlace is a method in an AI class
            {
                // if (chip.Position > 0)
                if (chip.Position > -1)
                {
                    var currentCell = boardCells[chip.Position];

                    if (currentCell.Top.Peek() != chip)
                    {
                        Debug.Log($"currentCell.Top.Peek() is not that very chip. The Top.Peek(): {currentCell.Top.Peek()}, chip: {chip}");
                    //     return false;
                    }

                    currentCell.Chips--;
                    if (currentCell.Chips == 0)
                    {
                        currentCell.Player = 0;
                    }
                    // if (physical) Debug.Log(physical + "BEFORE POP: " + currentCell);
                    currentCell.Top.Pop();
                    // if (physical) Debug.Log(physical + "AFTER POP: " + currentCell);
                }

                var targetCell = boardCells[pos];
                targetCell.Chips++;
                targetCell.Player = chip.Player;
                targetCell.Top.Push(chip);

                Debug.Log($"Move() from: {chip.Position}, to: {pos}" + " success");
                chip.Position = pos;
                return true;
            }
            
            // Debug.Log($"Move() chip: {chip}, pos: {pos}" + "Move() - couldn't place");
            return false;
        }

        public bool BoardPostpass(Dictionary<int, MoveOption> ptr, int lvl = 2)
        {
            bool leaf = true;
            foreach (var kvp in ptr)
            {
                leaf = false;
                AImovesBuf.Add(kvp.Key);
                var moveOption = kvp.Value;
                AImovesBuf.Add(moveOption.Score); // Assuming you want to add the Score to AImovesBuf similar to vv[3] in Lua
                if (BoardPostpass(moveOption.NextMoves, lvl + 1))
                {
                    if (moveOption.SomeValue > AIBestScore && lvl == MaxChain)
                    {
                        AIBestScore = moveOption.SomeValue;
                        moves = new List<int>(AImovesBuf); // Clone AImovesBuf to AI.moves
                    }
                }
                if (AImovesBuf.Count > 0) AImovesBuf.RemoveAt(AImovesBuf.Count - 1); // Undo the addition to simulate Lua's table.remove
            }
            if (AImovesBuf.Count > 0) AImovesBuf.RemoveAt(AImovesBuf.Count - 1); // This line might be adjusted based on how you handle AImovesBuf
            return leaf;
        }
        
        public void BoardPrepass(int currentPlayer, Dice dice)
        {
            currPlayer = currentPlayer;
            _double = dice.D1 == dice.D2;
            
            int secondPlayer = currPlayer == 1 ? 2 : 1;
            
            var firstCell = board.A[AIloop(secondPlayer, 0)]; // Assuming AIloop is a method that handles looping player index
            gameStart = firstCell.Chips > 2 && firstCell.Player == secondPlayer;
            
            if (board.A[AIloop(currPlayer, 0)].Player != currPlayer)
            {
                gameStart = false;
            }
            Debug.Log($"gameStart: {gameStart}");
            // if (board.A[(currPlayer - 1) * 12 + 1].Chips == 15 && doubleRoll &&
            if (board.A[(currPlayer - 1) * 12].Chips == 15 && _double &&
                (dice.D1 == 3 || dice.D1 == 4 || dice.D1 == 6))
            {
                allowTwoHead = true;
            }
            else
            {
                allowTwoHead = false;
            }
            
            AIenemyBottomPos = -1;
            AIenemyTopPos = 24;
            hasInHome = false;
            AIplLast = new int[] { -1, -1 };
            AIplFirst = new int[] { 24, 24 };
            AIinHome = new int[] { -1, -1 };
            // AIplLast = new int[] { 0, 0 };
            // AIplFirst = new int[] { 23, 23 };
            // AIinHome = new int[] { 0, 0 };
            AIaddWeights = new int[24]; // Assuming board has 24 positions, index 0 unused or special case
            AIBestScore = -10000;
            
            for (int i = 0; i < 24; i++)
            {
                var cell = board.A[i];
                var playerCell = board.A[AIloop(currPlayer, i)];
                
                if (playerCell.Player != secondPlayer)
                {
                    int pairCount = 0;
                    for (int j = i + 1; j < 24; j++)
                    {
                        if (board.A[AIloop(currPlayer, j)].Player == secondPlayer)
                        {
                            pairCount++;
                        }
                        else
                        {
                            break;
                        }
                    }
                    
                    for (int j = i - 1; j >= 0; j--)
                    {
                        if (board.A[AIloop(currPlayer, j)].Player == secondPlayer)
                        {
                            pairCount++;
                        }
                        else
                        {
                            break;
                        }
                    }
                    
                    if (pairCount > 1)
                    {
                        AIaddWeights[i] = pairCount;
                    }
                }
                
                if (cell.Chips > 0)
                {
                    AIplLast[cell.Player - 1] = Math.Max(AIloop(cell.Player, i), AIplLast[cell.Player - 1]);
                    AIplFirst[cell.Player - 1] = Math.Min(AIloop(cell.Player, i), AIplFirst[cell.Player - 1]);
                }
                
                if (playerCell.Player == secondPlayer)
                {
                    if (i > 11 && AIenemyTopPos > i) AIenemyTopPos = i;
                    if (i < 12 && AIenemyBottomPos < i) AIenemyBottomPos = i;
                }
                else if (playerCell.Player == currPlayer && i < 6)
                {
                    hasInHome = true;
                }
                
                if (AIloop(1, i) > 17) AIinHome[0] += cell.Player == 1 ? cell.Chips : 0;
                if (AIloop(2, i) > 17) AIinHome[1] += cell.Player == 2 ? cell.Chips : 0;
            }
            
            AIinHome[0] += board.A[24].Chips;
            AIinHome[1] += board.A[25].Chips;
        }
    }
}
