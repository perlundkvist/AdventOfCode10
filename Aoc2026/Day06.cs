using System.Diagnostics;

namespace AdventOfCode10.Aoc2026
{
    internal class Day06 : DayBase
    {
        internal void Run()
        {
            var input = GetInput("2026_06");

            var lights = new Dictionary<int, Light>();

            foreach (var line in input)
            {
                var parts = line.Split("-");
                var lightId = int.Parse(parts[0]);
                var connections = parts[1].Split(",").Select(int.Parse).ToList();
                if (!lights.ContainsKey(lightId))
                    lights[lightId] = new Light(lightId);
                lights[lightId].Connections.AddRange(connections);
                lights[lightId].Connections = lights[lightId].Connections.Where(x => x != lightId).Distinct().ToList();
                foreach (var connection in connections)
                {
                    if (!lights.ContainsKey(connection))
                        lights[connection] = new Light(connection);
                    if (!lights[connection].Connections.Contains(lightId))
                        lights[connection].Connections.Add(lightId);
                }
            }

            Console.WriteLine($"Total lights: {lights.Count}.");

            foreach (var light in lights.Values.Where(l => l.Connections.Count < 4))
            {
                light.CalculateDistanceToEdge(lights);
            }

            while (true)
            {
                if (lights.Values.All(l => l.DistanceToEdge != int.MaxValue))
                    break;
                var connectedLights = lights.Values.Where(l => l.DistanceToEdge != int.MaxValue).Select(l => l.Id).ToList();
                foreach (var light in lights.Values.Where(l => l.DistanceToEdge == int.MaxValue && l.Connections.Any(c => connectedLights.Contains(c))))
                {
                    if (light.Connections.All(c => lights[c].DistanceToEdge == int.MaxValue))
                        continue;
                    light.CalculateDistanceToEdge(lights);
                }
            }

            foreach (var light in lights)
            {
                Console.WriteLine(light.Value);
            }

            var middle = lights.Values.OrderByDescending(l => l.DistanceToEdge).First();
            Console.WriteLine($"Middle light: {middle.Id}, Distance to edge: {middle.DistanceToEdge}. 571 is too high");
        }

        private class Light
        {
            public int Id { get; set; }
            public List<int> Connections { get; set; } = [];
            public int DistanceToEdge { get; private set; } = int.MaxValue;

            public Light(int id)
            {
                Id = id;
            }

            public void CalculateDistanceToEdge(Dictionary<int, Light> lights)
            {
                if (DistanceToEdge != int.MaxValue)
                    return;
                if (Connections.Count < 4)
                {
                    DistanceToEdge = 0;
                    return;
                }
                var dist1 = lights[Connections[0]].DistanceToEdge;
                var dist2 = lights[Connections[1]].DistanceToEdge;
                var dist3 = lights[Connections[2]].DistanceToEdge;
                var dist4 = lights[Connections[3]].DistanceToEdge;

                if (dist1 == int.MaxValue && dist2 == int.MaxValue && dist3 == int.MaxValue && dist4 == int.MaxValue)
                    return;
                DistanceToEdge = Math.Min(Math.Min(dist1, dist2), Math.Min(dist3, dist4)) + 1;
            }

            override public string ToString()
            {
                return $"Light {Id}: Connections: {string.Join(",", Connections)}, DistanceToEdge: {DistanceToEdge}";
            }
        }

    }

}
