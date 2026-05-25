using System.Collections.Generic;
using System.Text;
using CheckersGame.Models.Enums;

namespace CheckersGame.Models
{
    /// <summary>Доска 8×8. A1 (x=0,y=0) — тёмная. Тёмные: (x+y)%2==0.</summary>
    public class Board
    {
        private readonly Cell[,] _cells = new Cell[8, 8];

        public Board()
        {
            for (int x = 0; x < 8; x++)
                for (int y = 0; y < 8; y++)
                    _cells[x, y] = new Cell(new Address(x, y), (x + y) % 2 == 0);
        }

        public Cell GetCell(Address a) => _cells[a.X, a.Y];
        public Cell GetCell(int x, int y) => _cells[x, y];
        public bool IsOnBoard(int x, int y) => x >= 0 && x < 8 && y >= 0 && y < 8;
        public Piece GetPiece(Address a) => _cells[a.X, a.Y].Piece;
        public bool IsEmpty(Address a) => _cells[a.X, a.Y].Piece == null;

        public void PlacePiece(Address a, Piece p) => _cells[a.X, a.Y].Piece = p;
        public void RemovePiece(Address a) => _cells[a.X, a.Y].Piece = null;

        public void MovePiece(Address from, Address to)
        {
            _cells[to.X, to.Y].Piece = _cells[from.X, from.Y].Piece;
            _cells[from.X, from.Y].Piece = null;
        }

        public int CountPieces(PlayerColor color)
        {
            int n = 0;
            for (int x = 0; x < 8; x++)
                for (int y = 0; y < 8; y++)
                    if (_cells[x, y].Piece?.Color == color) n++;
            return n;
        }

        public IEnumerable<(Address Address, Piece Piece)> GetPieces(PlayerColor color)
        {
            for (int x = 0; x < 8; x++)
                for (int y = 0; y < 8; y++)
                    if (_cells[x, y].Piece?.Color == color)
                        yield return (new Address(x, y), _cells[x, y].Piece);
        }

        public void SetupInitialPosition()
        {
            for (int x = 0; x < 8; x++)
                for (int y = 0; y < 8; y++)
                    _cells[x, y].Piece = null;

            // Белые: ряды 1-3 (y=0-2)
            for (int y = 0; y < 3; y++)
                for (int x = 0; x < 8; x++)
                    if ((x + y) % 2 == 0)
                        _cells[x, y].Piece = new Piece(PlayerColor.White);

            // Чёрные: ряды 6-8 (y=5-7)
            for (int y = 5; y < 8; y++)
                for (int x = 0; x < 8; x++)
                    if ((x + y) % 2 == 0)
                        _cells[x, y].Piece = new Piece(PlayerColor.Black);
        }

        ///<summary>y-индекс ряда превращения: белые → 7 (ряд 8), чёрные → 0 (ряд 1).</summary>
        public static int GetKingRow(PlayerColor color) => color == PlayerColor.White ? 7 : 0;


        /// <summary>Строка-хэш позиции для определения троекратного повторения.</summary>
        public string GetPositionHash()
        {
            var sb = new StringBuilder(64);
            for (int y = 0; y < 8; y++)
                for (int x = 0; x < 8; x++)
                {
                    var p = _cells[x, y].Piece;
                    if (p == null) sb.Append('.');
                    else if (p.Color == PlayerColor.White && p.IsMan) sb.Append('w');
                    else if (p.Color == PlayerColor.White && p.IsKing) sb.Append('W');
                    else if (p.Color == PlayerColor.Black && p.IsMan) sb.Append('b');
                    else  sb.Append('B');
                }
            return sb.ToString();
        }
    }
}
