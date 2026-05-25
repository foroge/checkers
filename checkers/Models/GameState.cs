using System.Collections.Generic;
using CheckersGame.Models.Enums;

namespace CheckersGame.Models
{
    public class GameState
    {
        public Board Board { get; }
        public GameMode Mode { get; }
        public PlayerInfo WhitePlayer { get; }
        public PlayerInfo BlackPlayer { get; }
        public PlayerColor CurrentPlayer { get; set; } = PlayerColor.White;
        public GameStatus Status { get; set; } = GameStatus.Playing;
        public WinReason WinReason { get; set; } = WinReason.None;
        public PlayerColor? Winner { get; set; }

        public List<MoveRecord> MoveHistory { get; } = new List<MoveRecord>();
        public int TotalMoveCount { get; set; } = 0;

        /// Ходов дамками подряд без боя и без хода простой (для правила 15 ходов)
        public int KingOnlyMovesCount { get; set; } = 0;

        private readonly Dictionary<string, int> _positionCounts = new Dictionary<string, int>();

        public bool IsFinished => Status != GameStatus.Playing;

        public PlayerInfo CurrentPlayerInfo => CurrentPlayer == PlayerColor.White ? WhitePlayer : BlackPlayer;
        public PlayerColor Opponent => CurrentPlayer == PlayerColor.White ? PlayerColor.Black : PlayerColor.White;
        public PlayerInfo OpponentInfo => CurrentPlayer == PlayerColor.White ? BlackPlayer : WhitePlayer;

        public GameState(GameMode mode, PlayerInfo white, PlayerInfo black)
        {
            Mode = mode; 
            WhitePlayer = white; 
            BlackPlayer = black;
            Board = new Board();
            Board.SetupInitialPosition();
        }

        public void SwitchPlayer() =>
            CurrentPlayer = CurrentPlayer == PlayerColor.White ? PlayerColor.Black : PlayerColor.White;

        public void AddMoveRecord(MoveRecord r)
        {
            r.MoveNumber = ++TotalMoveCount;
            MoveHistory.Add(r);
        }

        /// <summary>Регистрирует позицию; возвращает true при третьем повторении.</summary>
        public bool RegisterPosition()
        {
            var h = Board.GetPositionHash();
            if (!_positionCounts.ContainsKey(h)) _positionCounts[h] = 0;
            return ++_positionCounts[h] >= 3;
        }
    }
}
