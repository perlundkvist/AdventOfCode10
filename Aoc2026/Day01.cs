namespace AdventOfCode10.Aoc2026
{
    internal class Day01 : DayBase
    {
        internal void Run()
        {
            var input = GetInput("2026_01");

            var ids = new List<int>();

            foreach (var line in input)
            {
                ids.Add(int.Parse(line));
            }

            var group = ids.GroupBy(x => x);
            group = group.OrderByDescending(x => x.Count()).ToList();
            var common = group.Take(3).ToList();

            var mult = 1;
            foreach (var c in common)
                mult *= c.Key;

            Console.WriteLine($"Code: {mult}");

            group = group.OrderBy(x => x.Count()).ToList();
            common = group.Take(3).ToList();

            mult = 1;
            foreach (var c in common)
                mult *= c.Key;
            Console.WriteLine($"Code2: {mult}");

        }

    }
}
