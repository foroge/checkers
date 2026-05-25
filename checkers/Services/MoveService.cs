using System.Linq;
using CheckersGame.Models;
using CheckersGame.Models.Enums;
using CheckersGame.Services.Interfaces;

namespace CheckersGame.Services
{
    public class MoveService
    {
        private readonly IRuleSet _rules;
        public MoveService(IRuleSet rules) => _rules = rules;

        public System.Collections.Generic.IEnumerable<Address> GetDestinations(GameState state, Address from) =>
            _rules.GetValidMoves(state.Board, from, state.CurrentPlayer);

        public bool IsHighlightedDest(GameState state, Address from, Address to) =>
            GetDestinations(state, from).Contains(to);

        /// <summary>
        /// Выполняет ход. Возвращает Move с деталями или null если запрещён.
        /// Снимает взятые, двигает шашку, производит в дамку, обновляет счётчики авто-ничьи.
        /// </summary>
        public Move ExecuteMove(GameState state, Address from, Address to)
        {
            var dests = _rules.GetValidMoves(state.Board, from, state.CurrentPlayer).ToList();
            if (!dests.Contains(to)) return null;

            var board = state.Board;
            var allCaptures = CombatService.FindAllCaptures(board, from, state.CurrentPlayer);

            Move executed;
            bool isCapture = allCaptures.Count > 0;

            if (isCapture)
            {
                var pool = state.Mode == GameMode.Brazilian
                    ? CombatService.FindMaxCaptures(board, from, state.CurrentPlayer)
                    : allCaptures;

                executed = pool.FirstOrDefault(m => m.To == to);
                if (executed == null) return null;

                foreach (var cap in executed.CapturedPieces) board.RemovePiece(cap);
                state.KingOnlyMovesCount = 0;
            }
            else
            {
                executed = new Move(from, to);
            }

            board.MovePiece(from, to);

            // Превращение в дамку
            var moved = board.GetPiece(to);
            if (moved.IsMan && to.Y == Board.GetKingRow(state.CurrentPlayer))
            {
                moved.Promote();
                executed.IsPromotion = true;
                state.KingOnlyMovesCount = 0;
            }

            // Счётчик 15 ходов (тихий ход дамкой увеличивает; простая и взятие — сбрасывают)
            if (!isCapture && !executed.IsPromotion)
                state.KingOnlyMovesCount = moved.IsKing ? state.KingOnlyMovesCount + 1 : 0;

            return executed;
        }

        public bool CheckWin(GameState state, out WinReason reason) =>
            _rules.CheckWin(state.Board, state.CurrentPlayer, out reason);

        public bool CheckAutoDraw(GameState state, out WinReason reason)
        {
            if (state.KingOnlyMovesCount >= 15) { reason = WinReason.AutoDrawMoves;  return true; }
            if (state.RegisterPosition()) { reason = WinReason.AutoDrawRepeat; return true; }
            reason = WinReason.None; return false;
        }
    }
}
