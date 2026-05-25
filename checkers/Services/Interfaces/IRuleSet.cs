using System.Collections.Generic;
using CheckersGame.Models;
using CheckersGame.Models.Enums;

namespace CheckersGame.Services.Interfaces
{
    public interface IRuleSet
    {
        GameMode Mode { get; }
        int GetForwardDirection(PlayerColor player);
        IEnumerable<Address> GetValidMoves(Board board, Address from, PlayerColor player);
        bool HasAnyCapture(Board board, PlayerColor player);
        bool HasAnyMove(Board board, PlayerColor player);
        IEnumerable<Move> GetCaptureMoves(Board board, Address from, PlayerColor player);
        bool CheckWin(Board board, PlayerColor justMoved, out WinReason reason);
    }
}
