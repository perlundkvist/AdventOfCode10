using System.Diagnostics;

namespace AdventOfCode10.Aoc2026
{
    internal class Day09 : DayBase
    {
        internal void Run()
        {
            var input = GetInput("2026_09s");
            var map = new HashSet<Position<char>>();
            var map2 = new char[input.Count, input[0].Length];
            var sw = Stopwatch.StartNew();
            for (var line = 0; line < input.Count; line++)
            {
                for (var col = 0; col < input[line].Length; col++)
                {
                    var tile = input[line][col];
                    map.Add(new Position<char>(line, col, tile));
                    map2[line, col] = tile;
                }
            }
            Console.WriteLine($"Time: {sw}");
            sw.Restart();

            while (true)
            {
                var found = false;
                foreach (var tile in map.Where(t => t.Value == '.'))
                {
                    found =  UpdateTile2(tile, map2);
                }
                if (!found)
                    break;
            }

            Console.WriteLine($"Time: {sw} ms");

            Logg.DoLog = true;
            DrawMap(map2);

            //Position.Print(map);

            //Console.WriteLine($"Total value: {numbers.Sum()}. 8590 too low");

        }

        private bool UpdateTile(Position<char> tile, HashSet<Position<char>> map)
        {
            var adjacent = tile.GetSurrounding<char>(map);
            if (adjacent.up == null && adjacent.left == null)
            { 
                tile.Value = 'F';
            }
            else if (adjacent.up == null && adjacent.right == null)
            {
                tile.Value = '7';
            }
            else if (adjacent.down == null && adjacent.left == null)
            {
                tile.Value = 'L';
            }
            else if (adjacent.down == null && adjacent.right == null)
            {
                tile.Value = 'J';
            }
            return tile.Value != '.';
        }

        private bool UpdateTile2(Position<char> tile, char[,] map)
        {
            var adjacent = tile.GetSurrounding<char>(map);
            if (adjacent.up == null && adjacent.left == null)
            {
                tile.Value = 'F';
                map[tile.Line, tile.Col] = 'F';
            }
            else if (adjacent.up == null && adjacent.right == null)
            {
                tile.Value = '7';
                map[tile.Line, tile.Col] = '7'; 
            }
            else if (adjacent.down == null && adjacent.left == null)
            {
                tile.Value = 'L';
                map[tile.Line, tile.Col] = 'L';
            }
            else if (adjacent.down == null && adjacent.right == null)
            {
                tile.Value = 'J';
                map[tile.Line, tile.Col] = 'J';
            }
            return tile.Value != '.';
        }
    }
}
