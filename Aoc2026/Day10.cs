namespace AdventOfCode10.Aoc2026 
{
    internal class Day10 : DayBase
    {

        private int shortest = int.MaxValue;
        internal void Run()
        {

            Logg.DoLog = false;

            var input = GetInput("2026_10");

            var maps = GetMaps(input);

            var instructionCount = 1L;
            foreach (var map in maps)
            {
                Console.WriteLine($"Map: {map.Count} lines, {map[0].Length} cols");
                var mapParts = GetMapParts(map);
                var partCount = 0;
                foreach (var part in mapParts)
                {
                    partCount += GetShortest(part);
                }
                instructionCount *= partCount;
            }

            Console.WriteLine($"Instruction count: {instructionCount}. 1222967296 is too low");
        }

        private List<List<string>> GetMaps(List<string> input)
        {
            var maps = new List<List<string>>();
            var map = new List<string>();
            foreach (var line in input)
            {
                if (line == "")
                {
                    maps.Add(map);
                    map = new List<string>();
                }
                else
                {
                    map.Add(line);
                }
            }
            maps.Add(map);
            return maps;
        }

        private List<char[,]> GetMapParts(List<string> map)
        {
            var starts = Position.GetMap(map, '@');
            var ends = Position.GetMap(map, 'S');
            var parts = new List<char[,]>();
            var charMap = GetMap(map);
            foreach (var start in starts)
            {
                var end = ends.OrderBy(e => e.Col).First(e => e.Col >= start.Col);
                var part = new char[map.Count, end.Col - start.Col + 3];
                // Copy an area of the map from start.Col - 1 to end.Col + 1 and from 0 to map.Count
                for (var line = 0; line < map.Count; line++)
                {
                    for (var col = start.Col - 1; col <= end.Col + 1; col++)
                    {
                        part[line, col - start.Col + 1] = charMap[line, col];
                    }
                }
                parts.Add(part);
                DrawMap(part, start, new HashSet<Position>());
            }
            return parts;
        }

        private int GetShortest(char[,] map)
        {
            var startPos = new Position(1, 1);
            var endPos = new Position(map.GetLength(0) - 2, map.GetLength(1) - 2);
            var visited = new HashSet<Position>();

            Console.WriteLine($"Start: {startPos}-{map[startPos.Line, startPos.Col]}. End: {endPos}-{map[endPos.Line, endPos.Col]}");

            shortest = int.MaxValue;
            var moves = new Stack<(Position startPos, Position endPos, int steps, HashSet<Position> visited)>();

            moves.Push((startPos, endPos, 0, visited));
            while (moves.Any())
            {
                var move = moves.Pop();
                var toAdd = Move2(move.startPos, move.endPos, move.steps, map, move.visited);
                toAdd.ForEach(m => moves.Push(m));
            }

            Console.WriteLine($"Shortest route: {shortest}.");
            return shortest;
        }

        private List<(Position startPos, Position endPos, int steps, HashSet<Position> visited)> Move2(Position startPos, Position endPos, int steps, char[,] map, HashSet<Position> visited)
        {
            var moves = new List<(Position startPos, Position endPos, int steps, HashSet<Position> visited)>();
            if (startPos == endPos)
            {
                shortest = Math.Min(steps, shortest);
                Console.WriteLine($"Found end: {steps}. Shortest: {shortest}");
                return moves;
            }
            DrawMap(map, startPos, visited);
            visited.Add(startPos);
            var (up, down, left, right) = startPos.GetSurroundingFromCharMap(map);
            var next = right;
            if (ShouldTry(next, Direction.Right, map, visited))
                moves.Add(new(next, endPos, steps + 1, [.. visited]));
            next = down;
            if (ShouldTry(next, Direction.Down, map, visited))
                moves.Add(new(next, endPos, steps + 1, [.. visited]));
            next = left;
            if (ShouldTry(next, Direction.Left, map, visited))
                moves.Add(new(next, endPos, steps + 1, [.. visited]));
            next = up;
            if (ShouldTry(next, Direction.Up, map, visited))
                moves.Add(new(next, endPos, steps + 1, [.. visited]));
            return moves;
        }

        private bool ShouldTry(Position? next, Direction direction, char[,] map, HashSet<Position> visited)
        {
            if (next == null || !IsPath(next, map))
                return false;
            if (visited.Contains(next))
                return false;
            var c = map[next.Line, next.Col];
            var tryIt = c switch
            {
                '.' or 'S' => true,
                _ => false
            };

            if (!tryIt)
                return false;

            Logg.WriteLine($"Try {next}");
            return true;
        }

        private bool IsPath(Position pos, char[,] map)
        {
            var c = map[pos.Line, pos.Col];
            return c switch
            {
                '.' or 'S' => true,
                _ => false
            };
        }

        private void DrawMap(char[,] map, Position? current = null, HashSet<Position>? visited = null)
        {
            if (!Logg.DoLog)
                return;
            var lines = map.GetLength(0);
            var cols = map.GetLength(1);
            for (var l = 0; l < lines; l++)
            {
                for (var c = 0; c < cols; c++)
                {
                    var draw = visited != null && visited.Contains(new Position(l, c)) ? 'O' :
                        current != null && current.Line == l && current.Col == c ? 'x' :
                        map[l, c];
                    Logg.Write($"{draw}");
                }
                Logg.WriteLine();
            }
            Logg.WriteLine();
        }

        private char[,] GetMap(List<string> input)
        {
            var map = new char[input.Count, input.First().Length];
            var lines = map.GetLength(0);
            var cols = map.GetLength(1);
            for (var l = 0; l < lines; l++)
            {
                var line = input[l];
                for (var c = 0; c < cols; c++)
                {
                    map[l, c] = line[c];
                }
            }
            return map;
        }

        private char[,] GetMap2(List<string> input)
        {
            var map = new char[input.Count, input.First().Length];
            var lines = map.GetLength(0);
            var cols = map.GetLength(1);
            for (var l = 0; l < lines; l++)
            {
                // ^, >, v, and <
                var line = input[l].Replace('^', '.').Replace('>', '.').Replace('v', '.').Replace('<', '.');
                for (var c = 0; c < cols; c++)
                {
                    map[l, c] = line[c];
                }
            }
            return map;
        }
    }
}
