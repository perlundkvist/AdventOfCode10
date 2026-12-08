namespace AdventOfCode10.Aoc2026
{
    internal class Day08 : DayBase
    {
        internal void Run()
        {
            var input = GetInput("2026_08");

            var seed = input[0].Split(':', StringSplitOptions.TrimEntries)[1];
            var start = int.Parse(input[1].Split(':', StringSplitOptions.TrimEntries)[1]);
            var length = int.Parse(input[2].Split(':', StringSplitOptions.TrimEntries)[1]);

            var step = 1;
            while (seed.Length < start + length)
            {
                var extend = seed.Substring(step - 1, step);
                step++;
                seed += new string(extend.Reverse().ToArray());
            }

            var password = seed.Substring(start-1, length);
            Console.WriteLine($"Password: {password}");
        }

    }
}
