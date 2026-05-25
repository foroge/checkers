using System;

namespace CheckersGame.Models
{
    public sealed class Address: IEquatable<Address>
    {
        public char Column { get; }
        public int Row { get; }
        public int X => Column - 'A';
        public int Y => Row - 1;

        public Address(char column, int row)
        {
            column = char.ToUpper(column);
            if (column < 'A' || column > 'H') throw new ArgumentOutOfRangeException(nameof(column));
            if (row < 1 || row > 8) throw new ArgumentOutOfRangeException(nameof(row));
            Column = column; Row = row;
        }

        public Address(int x, int y) : this((char)('A' + x), y + 1) { }

        public static Address TryCreate(int x, int y)
        {
            if (x < 0 || x > 7 || y < 0 || y > 7)
            {
                return null;
            }
            return new Address(x, y);
        }

        public override string ToString() => $"{Column}{Row}";

        public bool Equals(Address other) { 
            return other is not null && Column == other.Column && Row == other.Row; 
        }
        public override bool Equals(object obj) {
            return Equals(obj as Address);
        }
        public override int GetHashCode() { unchecked { return (Column * 397) ^ Row; } }

        public static bool operator ==(Address a, Address b)
        {
            return ReferenceEquals(a, b) || (a is not null && a.Equals(b));
        }
            
        public static bool operator !=(Address a, Address b) => !(a == b);
    }
}
