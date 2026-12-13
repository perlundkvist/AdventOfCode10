using System.Diagnostics;

namespace AdventOfCode10.Aoc2026
{
    internal class Day06 : DayBase
    {
        internal void Run()
        {
            var input = GetInput("2026_06s");

            var lights = new Dictionary<int, List<int>>();

            foreach (var line in input)
            {
                var parts = line.Split("-");
                var lightId = int.Parse(parts[0]);
                var connections = parts[1].Split(",").Select(int.Parse).ToList();
                if (!lights.ContainsKey(lightId))
                    lights[lightId] = connections;
                lights[lightId].AddRange(connections);
                lights[lightId] = lights[lightId].Where(x => x != lightId).Distinct().ToList();
                foreach (var connection in connections)
                {
                    if (!lights.ContainsKey(connection))
                        lights[connection] = new List<int>();
                    if (!lights[connection].Contains(lightId))
                        lights[connection].Add(lightId);
                }
            }

            var centerDistance = (int)Math.Sqrt(lights.Count);
            Console.WriteLine($"Total lights: {lights.Count}, center distance: {centerDistance}.");

            //foreach (var light in lights)
            //{
            //    Console.WriteLine($"Light {light.Key}: {string.Join(",", light.Value)}");
            //}


        }

    }

}
