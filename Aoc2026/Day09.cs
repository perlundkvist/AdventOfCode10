using System.Diagnostics;
using static AdventOfCode10.DayBase;

namespace AdventOfCode10.Aoc2026
{
    internal class Day09 : DayBase
    {
        internal void Run()
        {
            var input = GetInput("2026_09");
            var map = new char[input.Count, input[0].Length];
            var sw = Stopwatch.StartNew();
            for (var line = 0; line < input.Count; line++)
            {
                for (var col = 0; col < input[line].Length; col++)
                {
                    var tile = input[line][col];
                    map[line, col] = tile;
                }
            }
            Console.WriteLine($"Time: {sw}");
            sw.Restart();

            while (true)
            {
                var found = false;
                for (var line = 0; line < map.GetLength(0); line++)
                {
                    for (var col = 0; col < map.GetLength(1); col++)
                    {
                        found = UpdateTile2(line, col, map) || found;
                    }
                }
                if (!found)
                    break;
            }

            Console.WriteLine($"Time: {sw} ms");
            sw.Restart();   
            if (input.Count < 15)
                DrawMap(map);

            var maxLine = map.GetLength(0);
            var maxCol = map.GetLength(1);
            var totalCost = 0L;
            for (var line = 0; line < maxLine; line++)
            {
                for (var col = 0; col < maxCol; col++)
                {
                    var tile = map[line, col];
                    var cost = tile switch
                    {
                        '|' => 2,
                        '-' => 3,
                        'F' => 5,
                        '7' => 7,
                        'L' => 11,
                        'J' => 13,
                        _ => 0
                    };  
                    totalCost += cost * (1 + line + col * 1000);
                }
            }

            Console.WriteLine($"Time: {sw} ms");
            Console.WriteLine($"Total cost: {totalCost}");

        }

        private bool UpdateTile2(int line, int col, char[,] map)
        {
            if (map[line, col] != '.')
                return false;
            var current = new Position<char>(line, col, map[line, col]);
            var adjacent = current.GetSurroundingT(map);
            map[line, col] = GetValue(adjacent);
            return map[line, col] != '.';
        }

        private char GetValue((Position<char>? up, Position<char>? down, Position<char>? left, Position<char>? right) adjacent)
        {
            if (CanConnectUp(adjacent.up) && CanConnectDown(adjacent.down))
                return '|';
            if (CanConnectUp(adjacent.up) && CanConnectLeft(adjacent.left))
                return 'J';
            if (CanConnectUp(adjacent.up) && CanConnectRight(adjacent.right))
                return 'L';
            if (CanConnectDown(adjacent.down) && CanConnectLeft(adjacent.left))
                return '7';
            if (CanConnectDown(adjacent.down) && CanConnectRight(adjacent.right))
                return 'F';
            if (CanConnectLeft(adjacent.left) && CanConnectRight(adjacent.right))
                return '-';

            if (IsBlockedUp(adjacent.up) && IsBlockedLeft(adjacent.left))
                return 'F';
            if (IsBlockedUp(adjacent.up) && IsBlockedRight(adjacent.right))
                return '7';
            if (IsBlockedDown(adjacent.down) && IsBlockedLeft(adjacent.left))
                return 'L';
            if (IsBlockedDown(adjacent.down) && IsBlockedRight(adjacent.right))
                return 'J';
            if (IsBlockedUp(adjacent.up) && IsBlockedDown(adjacent.down))
                return '-';
            if (IsBlockedLeft(adjacent.left) && IsBlockedRight(adjacent.right))
                return '|';

            return '.';
        }

        private bool CanConnectUp(Position<char>? up) => (up != null && (up.Value == '|' || up.Value == 'F' || up.Value == '7'));
        
        private bool CanConnectDown(Position<char>? down) => (down != null && (down.Value == '|' || down.Value == 'L' || down.Value == 'J'));
        private bool CanConnectLeft(Position<char>? left) => (left != null && (left.Value == '-' || left.Value == 'L' || left.Value == 'F'));
        private bool CanConnectRight(Position<char>? right) => (right != null && (right.Value == '-' || right.Value == 'J' || right.Value == '7'));

        private bool IsBlockedUp(Position<char>? up) => (up == null || up.Value == '-' || up.Value == 'L' || up.Value == 'J' || up.Value == '#');

        private bool IsBlockedDown(Position<char>? down) => (down == null || down.Value == '-' || down.Value == '7' || down.Value == 'F' || down.Value == '#');

        private bool IsBlockedLeft(Position<char>? left) => (left == null || left.Value == '|' || left.Value == '7' || left.Value == 'J' || left.Value == '#');

        private bool IsBlockedRight(Position<char>? right) => (right == null || right.Value == '|' || right.Value == 'L' || right.Value == 'F' || right.Value == '#');  
    }
}
