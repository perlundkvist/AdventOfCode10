using System.Diagnostics;

namespace AdventOfCode10.Aoc2026
{
    internal class Day11 : DayBase
    {
        internal void Run()
        {
            var input = GetInput("2026_11");
            var operators = new List<Operator>();
            var sw = Stopwatch.StartNew();

            foreach (var line in input)
            {
                Operator op = new Operator();
                var parts = line[6..].Split(" if ");
                var operation = parts[0].Split(' ', StringSplitOptions.TrimEntries);
                if (operation[1] == "+")
                {
                    var value = long.Parse(operation[2]);
                    op.Type = Operator.OperatorType.Add;
                    op.Value1 = value;
                }
                else if (operation[1] == "-")
                {
                    var value = long.Parse(operation[0]);
                    op.Type = Operator.OperatorType.Substract;
                    op.Value1 = value;
                }
                if (parts.Count() > 1)
                {
                    var comparison = parts[1].Split(' ', StringSplitOptions.TrimEntries);
                    if (comparison[1] == ">")
                        op.Comparison = Operator.OperatorType.Greater;
                    else if (comparison[1] == "<")
                        op.Comparison = Operator.OperatorType.Lower;
                    op.Value2 = long.Parse(comparison[2]);
                }
                operators.Add(op);
            }   

            Console.WriteLine($"Time: {sw}");
            sw.Restart();

            var item = 2026L;
            foreach (var op in operators)
            {
                item = op.Apply(item);
            }

            Console.WriteLine($"Value: {item}");
            Console.WriteLine($"Time: {sw} ms");
                        
            //Console.WriteLine($"Total value: {numbers.Sum()}. 8590 too low");

        }


        class Operator
        {
            public enum OperatorType
            {
                Add,
                Substract,
                Greater,
                Lower,
            }

            public OperatorType Type { get; set; }
            public long Value1 { get; set; }
            public OperatorType? Comparison { get; set; }
            public long Value2 { get; set; }

            public long Apply(long input)
            {
                if (Comparison.HasValue)
                {
                    if (Comparison.Value == OperatorType.Greater && input <= Value2)
                        return input;
                    if (Comparison.Value == OperatorType.Lower && input >= Value2)
                        return input;
                }
                switch (Type)
                {
                    case OperatorType.Add:
                        return input + Value1;
                    case OperatorType.Substract:
                        return Value1 - input;
                    default:
                        throw new NotImplementedException($"Operator {Type} not implemented");
                }
            }
        }
    }
}
