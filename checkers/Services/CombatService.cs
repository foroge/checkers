using System.Collections.Generic;
using System.Linq;
using CheckersGame.Models;
using CheckersGame.Models.Enums;

namespace CheckersGame.Services
{
    public static class CombatService
    {
        private static readonly (int dx, int dy)[] Dirs = { (1,1),(1,-1),(-1,1),(-1,-1) };

        public static List<Move> FindAllCaptures(Board board, Address from, PlayerColor player)
        {
            var piece = board.GetPiece(from);
            if (piece == null || piece.Color != player) return new List<Move>();
            var results = new List<Move>();
            if (piece.IsMan) DfsMan(board, from, from, player, new HashSet<string>(), new List<Address>(), results);
            else             DfsKing(board, from, from, player, new HashSet<string>(), new List<Address>(), results);
            return results;
        }

        public static List<Move> FindMaxCaptures(Board board, Address from, PlayerColor player)
        {
            var all = FindAllCaptures(board, from, player);
            if (all.Count == 0) return all;
            int max = all.Max(m => m.CapturedPieces.Count);
            return all.Where(m => m.CapturedPieces.Count == max).ToList();
        }

        public static bool PlayerHasCaptures(Board board, PlayerColor player)
        {
            foreach (var (addr, _) in board.GetPieces(player))
                if (FindAllCaptures(board, addr, player).Count > 0) return true;
            return false;
        }

        private static void DfsMan(Board board, Address start, Address cur, PlayerColor player,
            HashSet<string> capturedKeys, List<Address> capturedList, List<Move> results)
        {
            bool found = false;
            foreach (var (dx, dy) in Dirs)
            {
                var over = Address.TryCreate(cur.X + dx, cur.Y + dy);
                var land = Address.TryCreate(cur.X + 2*dx, cur.Y + 2*dy);
                if (over == null || land == null) continue;

                var overPiece = board.GetPiece(over);
                if (overPiece == null || overPiece.Color == player) continue;
                if (capturedKeys.Contains(over.ToString())) continue;

                var landPiece = board.GetPiece(land);
                bool landFree = landPiece == null || capturedKeys.Contains(land.ToString());
                if (!landFree) continue;

                found = true;
                string key = over.ToString();
                capturedKeys.Add(key); capturedList.Add(over);
                DfsMan(board, start, land, player, capturedKeys, capturedList, results);
                capturedList.RemoveAt(capturedList.Count - 1); capturedKeys.Remove(key);
            }
            if (!found && capturedList.Count > 0)
                results.Add(new Move(start, cur, new List<Address>(capturedList)));
        }

        private static void DfsKing(Board board, Address start, Address cur, PlayerColor player,
            HashSet<string> capturedKeys, List<Address> capturedList, List<Move> results)
        {
            bool found = false;
            foreach (var (dx, dy) in Dirs)
            {
                Address targetPos = null;
                int d = 1;
                while (board.IsOnBoard(cur.X + dx*d, cur.Y + dy*d))
                {
                    var scan      = new Address(cur.X + dx*d, cur.Y + dy*d);
                    var scanPiece = board.GetPiece(scan);
                    bool empty    = scanPiece == null || capturedKeys.Contains(scan.ToString());

                    if (empty)
                    {
                        if (targetPos != null)
                        {
                            found = true;
                            string key = targetPos.ToString();
                            capturedKeys.Add(key); capturedList.Add(targetPos);
                            DfsKing(board, start, scan, player, capturedKeys, capturedList, results);
                            capturedList.RemoveAt(capturedList.Count - 1); capturedKeys.Remove(key);
                        }
                        d++; continue;
                    }

                    if (scanPiece.Color == player || targetPos != null) break;
                    targetPos = scan; d++;
                }
            }
            if (!found && capturedList.Count > 0)
                results.Add(new Move(start, cur, new List<Address>(capturedList)));
        }
    }
}
