namespace AdventOfCode10.Aoc2026
{
    internal class Day02 : DayBase
    {
        internal void Run()
        {
            var input = GetInput("2026_02");
            var pattern = "roygbvroygbv";
            //var program = "obbvb";
            //var program = "roygbv";
            //var program = "vbgyor";
            //var program = "vvvvvv";
            var program = input[0];


            var distance = 0;
            var last = 0;

            foreach (var instruction in program)
            {
                var next = pattern.IndexOf(instruction, last + 1);
                distance += Math.Abs(next - last);
                //Console.WriteLine($"Distance: {(next - last)}");
                last = next % (pattern.Length / 2);
            }

            Console.WriteLine($"Total distance: {distance}");

            //program = "groovyyoyo";

            var r = program.Count(c => c == 'r');
            var o = program.Count(c => c == 'o');
            var y = program.Count(c => c == 'y');
            var g = program.Count(c => c == 'g');
            var b = program.Count(c => c == 'b');
            var v = program.Count(c => c == 'v');

            program = new string('r', r) + new string('v', v) + new string('b', b) + new string('g', g) + new string('y', y) + new string('o', o);
            distance = 0;
            last = 0;

            foreach (var instruction in program)
            {
                var next = pattern.IndexOf(instruction, last + 1);
                distance += Math.Abs(next - last);
                //Console.WriteLine($"Distance: {(next - last)}");
                last = next % (pattern.Length / 2);
            }

            Console.WriteLine($"Total distance: {distance}");

        }

    }
}
