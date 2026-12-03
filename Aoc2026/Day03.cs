namespace AdventOfCode10.Aoc2026
{
    internal class Day03 : DayBase
    {
        internal void Run()
        {
            var input = GetInput("2026_03");

            var map = new List<Position>();
            for (var line = 0; line < input.Count; line++)
            {
                for (var col = 0; col < input[line].Length; col++)
                {
                    if (input[line][col] == '#')
                        map.Add(new Position(line, col));
                }
            }

            var squares = 0;
            var count = 0;
            foreach (var pos in map)
            {
                //Console.WriteLine($"Checking: {pos}");
                Console.WriteLine($"Checking: {count++} / {map.Count}");
                var right = map.Where(p => p.Line == pos.Line && p.Col > pos.Col).ToList();
                foreach (var r in right)
                {
                    var dist = r.Col - pos.Col;
                    if (map.Any(p => p.Line == pos.Line + dist && p.Col == pos.Col) &&
                        map.Any(p => p.Line == pos.Line + dist && p.Col == r.Col))
                        squares++;
                }
            }

            Console.WriteLine($"Total squares: {squares}");

            squares = 0;
            count = 0;
            var squareList = new HashSet<Square>();

            foreach (var pos in map)
            {
                Console.WriteLine($"Checking: {count++} / {map.Count}");
                foreach (var pos2 in map.Where(p => p != pos && p.Line >= pos.Line && p.Col >= pos.Col))
                {
                    var lineDiff = pos2.Line - pos.Line;
                    var colDiff = pos2.Col - pos.Col;
                    var dist = pos.ManhattanDistance(pos2);
                    //Console.WriteLine($"Checking: dist: {dist} lineDiff: {lineDiff} colDiff: {colDiff}");
                    var pos3 = new Position(pos.Line + dist - lineDiff, pos.Col - lineDiff);
                    var pos4 = new Position(pos.Line + dist, pos.Col + dist - lineDiff - lineDiff);
                    //Console.WriteLine($"Checking: {pos} {pos2} {pos3} {pos4}");
                    if (map.Contains(pos3) && map.Contains(pos4))
                    {
                        if (!squareList.Contains(new Square(pos, pos2, pos3, pos4)))
                            squareList.Add(new Square(pos, pos2, pos3, pos4));
                    }   
                }
            }


            Console.WriteLine($"Squares: {squareList.Count}");

        }

    }
}
