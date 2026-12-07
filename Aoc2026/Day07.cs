namespace AdventOfCode10.Aoc2026
{
    internal class Day07 : DayBase
    {
        internal void Run()
        {
            var input = GetInput("2026_07");

            var locations = new List<Location>();

            foreach (var line in input)
            {
                var parts = line.Split(" ");
                if (parts[2] == "at")
                {
                    var coords = parts[3].Split(",");
                    locations.Add(new Location { Name = parts[0], Type = Location.LocationType.At, X = int.Parse(coords[0]), Y = int.Parse(coords[1]) });
                }
                else if (parts[3] == "from")
                {
                    var coords = parts[2].Split(",");
                    locations.Add(new Location { Name = parts[0], Type = Location.LocationType.From, Loc1 = parts[4], DistanceX = int.Parse(coords[0]), DistanceY = int.Parse(coords[1]) });
                }
                else if (parts[2] == "between")
                {
                    locations.Add(new Location { Name = parts[0], Type = Location.LocationType.Between, Loc1 = parts[3], Loc2 = parts[5] });
                }
            }

            var shovel = locations.Single(l => l.Name == "SHOVEL");
            SetLocation(shovel, locations);
            Console.WriteLine($"Shovel: {shovel}");

            foreach (var loc in locations)
            {
                SetLocation(loc, locations);
            }

            var map = locations.Where(l => l.Type == Location.LocationType.At).Select(l => new Position<string>(l.X, l.Y, l.Name)).ToList();
            var map2 = locations.Where(l => l.Type == Location.LocationType.At).Select(l => new Position(l.X, l.Y)).ToList();

            //Position.Print(map2, 'X', true);

            var x = locations.Single(l => l.Name == "X");
            Console.WriteLine($"X: {x}");

            foreach (var pos in map)
            {
                var around = pos.GetSurrounding45(map);
                if (around.downLeft != null && around.downRight != null && around.upLeft != null && around.upRight != null)
                {
                    Console.WriteLine($"Found X: {around.downLeft.Value} {around.downRight.Value} {around.upLeft.Value} {around.upRight.Value}");
                }
            }

        }

        private void SetLocation(Location loc, List<Location> locations)
        {
            if (loc.Type == Location.LocationType.At)
                return;
            if (loc.Type == Location.LocationType.From)
            {
                var fromLoc = locations.FirstOrDefault(l => l.Name == loc.Loc1 && l.Type == Location.LocationType.At) ??
                    locations.FirstOrDefault(l => l.Name == loc.Loc1);
                if (fromLoc == null)
                {
                    Console.WriteLine($"Could not find location {loc.Loc1} for {loc.Name}");
                    return;
                }
                SetLocation(fromLoc, locations);
                loc.X = fromLoc.X + loc.DistanceX;
                loc.Y = fromLoc.Y + loc.DistanceY;
            }
            else if (loc.Type == Location.LocationType.Between)
            {
                var loc1 = locations.FirstOrDefault(l => l.Name == loc.Loc1) ??
                    locations.FirstOrDefault(l => l.Name == loc.Loc1);
                var loc2 = locations.FirstOrDefault(l => l.Name == loc.Loc2) ??
                    locations.FirstOrDefault(l => l.Name == loc.Loc2);
                if (loc1 == null || loc2 == null)
                {
                    Console.WriteLine($"Could not find location(s) {(loc1 == null ? loc.Loc1 : "")} or {(loc2 == null ? loc.Loc2 : "")} for {loc.Name}");
                    return;
                }
                SetLocation(loc1, locations);
                SetLocation(loc2, locations);
                loc.X = (loc1.X + loc2.X) / 2;
                loc.Y = (loc1.Y + loc2.Y) / 2;
            }
        }

        class Location
        {
            public enum LocationType { At, From, Between }
            public string Name { get; set; } = string.Empty;
            public int X { get; set; }
            public int Y { get; set; }
            public LocationType Type { get; set; } 
            public string? Loc1 { get; set; }
            public string? Loc2 { get; set; }
            public int DistanceX { get; set; }
            public int DistanceY { get; set; }

            override public string ToString()
            {
                return $"Name: {Name}: ({X},{Y})";
            }
        }

    }
}
