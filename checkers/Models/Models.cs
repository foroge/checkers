using CheckersGame.Models.Enums;
using System.Collections.Generic;

namespace CheckersGame.Models
{
    public class Piece
    {
        public PlayerColor Color { get; }
        public PieceType Type { get; private set; }
        public bool IsKing => Type == PieceType.King;
        public bool IsMan => Type == PieceType.Man;
        public Piece(PlayerColor color, PieceType type = PieceType.Man) { Color = color; Type = type; }
        public void Promote() => Type = PieceType.King;
    }

    public class Cell
    {
        public Address Address { get; }
        public bool IsDark { get; }
        public Piece Piece { get; set; }
        public bool IsEmpty => Piece == null;

        public Cell(Address address, bool isDark) { Address = address; IsDark = isDark; }
    }

    public class Move
    {
        public Address From { get; }
        public Address To { get; }
        // Список фигур, которые "съедаются"
        public List<Address> CapturedPieces { get; }
        // Фигура делается королевой
        public bool IsPromotion { get; set; }
        // Фигура кого-нибудь съедает
        public bool IsCapture  => CapturedPieces != null && CapturedPieces.Count > 0;

        public Move(Address from, Address to, List<Address> capturedPieces = null, bool isPromotion = false)
        {
            From = from;
            To = to;
            CapturedPieces = capturedPieces ?? new List<Address>();
            IsPromotion = isPromotion;
        }
    }

    public class MoveRecord
    {
        public int MoveNumber { get; set; }
        public PlayerColor PlayerColor { get; set; }
        public Address From { get; set; }
        public Address To { get; set; }
        // Количество съедаемых фигур
        public int CaptureCount { get; set; }
        // Фигура делается королевой
        public bool IsPromotion { get; set; }
        public string DisplayText => $"{From} → {To}";
        public bool IsCapture => CaptureCount > 0;
    }

    public class PlayerInfo
    {
        public string Name { get; }
        public PlayerColor Color { get; }

        // Название и цвет игрока
        public PlayerInfo(string name, PlayerColor color)
        {
            Color = color;
            if (string.IsNullOrWhiteSpace(name))
            {
                Name = color == PlayerColor.White ? "Белые" : "Чёрные";
            }
            else
            {
                Name = name.Trim();
            }
        }
    }
}
