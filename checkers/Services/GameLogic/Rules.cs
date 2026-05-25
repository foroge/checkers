using System.Collections.Generic;
using System.Linq;
using CheckersGame.Models;
using CheckersGame.Models.Enums;
using CheckersGame.Services.Interfaces;

namespace CheckersGame.Services.GameLogic
{
    // ── Русские шашки ────────────────────────────────────────────────────────
    public class RussianRules : IRuleSet
    {
        private static readonly (int dx, int dy)[] Dirs = { (1,1),(1,-1),(-1,1),(-1,-1) };

        public virtual GameMode Mode => GameMode.Russian;
        public int GetForwardDirection(PlayerColor p) => p == PlayerColor.White ? 1 : -1;

        public virtual IEnumerable<Address> GetValidMoves(Board board, Address from, PlayerColor player)
        {
            var piece = board.GetPiece(from);
            if (piece == null || piece.Color != player) yield break;

            if (HasAnyCapture(board, player))
            {
                foreach (var m in CombatService.FindAllCaptures(board, from, player))
                    yield return m.To;
            }
            else
            {
                foreach (var d in QuietMoves(board, from, piece)) yield return d;
            }
        }

        public bool HasAnyCapture(Board board, PlayerColor player) =>
            CombatService.PlayerHasCaptures(board, player);

        public bool HasAnyMove(Board board, PlayerColor player) =>
            board.GetPieces(player).Any(t => GetValidMoves(board, t.Address, player).Any());

        public virtual IEnumerable<Move> GetCaptureMoves(Board board, Address from, PlayerColor player) =>
            CombatService.FindAllCaptures(board, from, player);

        public virtual bool CheckWin(Board board, PlayerColor justMoved, out WinReason reason)
        {
            var opp = justMoved == PlayerColor.White ? PlayerColor.Black : PlayerColor.White;
            if (board.CountPieces(opp) == 0) { reason = WinReason.NoPieces; return true; }
            if (!HasAnyMove(board, opp)) { reason = WinReason.NoMoves; return true; }
            reason = WinReason.None; return false;
        }

        protected IEnumerable<Address> QuietMoves(Board board, Address from, Piece piece)
        {
            if (piece.IsMan)
            {
                int fwd = GetForwardDirection(piece.Color);
                foreach (int dx in new[] { -1, 1 })
                {
                    var d = Address.TryCreate(from.X + dx, from.Y + fwd);
                    if (d != null && board.IsEmpty(d)) yield return d;
                }
            }
            else
            {
                foreach (var (dx, dy) in Dirs)
                {
                    int d = 1;
                    while (board.IsOnBoard(from.X + dx*d, from.Y + dy*d))
                    {
                        var dest = new Address(from.X + dx*d, from.Y + dy*d);
                        if (!board.IsEmpty(dest)) break;
                        yield return dest;
                        d++;
                    }
                }
            }
        }
    }

    // Бразильские шашки — максимальное взятие обязательно
    public class BrazilianRules : RussianRules
    {
        public override GameMode Mode => GameMode.Brazilian;

        public override IEnumerable<Address> GetValidMoves(Board board, Address from, PlayerColor player)
        {
            var piece = board.GetPiece(from);
            if (piece == null || piece.Color != player) yield break;

            if (HasAnyCapture(board, player))
            {
                int globalMax = GlobalMax(board, player);
                foreach (var m in CombatService.FindAllCaptures(board, from, player))
                    if (m.CapturedPieces.Count == globalMax) yield return m.To;
            }
            else
            {
                foreach (var d in QuietMoves(board, from, piece)) yield return d;
            }
        }

        public override IEnumerable<Move> GetCaptureMoves(Board board, Address from, PlayerColor player) =>
            CombatService.FindMaxCaptures(board, from, player);

        private int GlobalMax(Board board, PlayerColor player)
        {
            int max = 0;
            foreach (var (addr, _) in board.GetPieces(player))
            {
                var captures = CombatService.FindAllCaptures(board, addr, player);
                if (captures.Count > 0 && captures.Max(m => m.CapturedPieces.Count) > max)
                    max = captures.Max(m => m.CapturedPieces.Count);
            }
            return max;
        }
    }

    // Поддавки — цель инвертирована
    public class GiveawayRules : RussianRules
    {
        public override GameMode Mode => GameMode.Giveaway;

        public override bool CheckWin(Board board, PlayerColor justMoved, out WinReason reason)
        {
            // Победитель — тот, у кого САМОГО не осталось шашек или ходов
            if (board.CountPieces(justMoved) == 0) { reason = WinReason.NoPieces; return true; }
            if (!HasAnyMove(board, justMoved))     { reason = WinReason.NoMoves;  return true; }
            reason = WinReason.None; return false;
        }
    }

    // Фабрика
    public static class RuleSetFactory
    {
        public static IRuleSet Create(GameMode mode)
        {
            switch (mode)
            {
                case GameMode.Russian: return new RussianRules();
                case GameMode.Brazilian: return new BrazilianRules();
                case GameMode.Giveaway: return new GiveawayRules();
                default: throw new System.ArgumentOutOfRangeException(nameof(mode));
            }
        }
    }
}
