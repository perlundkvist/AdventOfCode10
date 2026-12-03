namespace AdventOfCode10;

public partial class DayBase
{
    public class Square
    {
        public Position TopLeft { get; }
        public Position TopRight { get; }
        public Position BottomLeft { get; }
        public Position BottomRight { get; }
        public Square(Position topLeft, Position topRight, Position bottomLeft, Position bottomRight)
        {
            var corners = new List<Position> { topLeft, topRight, bottomLeft, bottomRight };
            corners = corners.OrderBy(c => c.Line).ThenBy(c => c.Col).ToList();
            TopLeft = corners[0];
            TopRight = corners[1];
            BottomLeft = corners[2];
            BottomRight = corners[3];
        }

        override public string ToString()
        {
            return $"TL: {TopLeft.Line},{TopLeft.Col} TR: {TopRight.Line},{TopRight.Col} BL: {BottomLeft.Line},{BottomLeft.Col} BR: {BottomRight.Line},{BottomRight.Col}";
        }

        override public bool Equals(object? obj)
        {
            if (obj is not Square other)
                return false;
            return TopLeft.Equals(other.TopLeft) && TopRight.Equals(other.TopRight) && BottomLeft.Equals(other.BottomLeft) && BottomRight.Equals(other.BottomRight);
        }

        override public int GetHashCode()
        {
            return HashCode.Combine(TopLeft, TopRight, BottomLeft, BottomRight);
        }

    }
}