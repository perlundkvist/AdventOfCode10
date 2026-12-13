using System.Diagnostics;

namespace AdventOfCode10.Aoc2026
{
    internal class Day05 : DayBase
    {
        internal void Run()
        {
            var input = GetInput("2026_05")[0].Split(' ');

            var o = new Operator { Type = Operator.OperatorType.Octal};

            var numbers = new List<int>() { 0 };
            var results = new Dictionary<int, string>();

            var operators = new List<Operator>();
            foreach (var line in input)
            {
                var content = line[1..^1];
                var op = new Operator();
                if (content.StartsWith("*"))
                {
                    op.Type = Operator.OperatorType.Multiply;
                    op.Value1 = int.Parse(content[1..]);
                }
                else if (content.StartsWith("/"))
                {
                    op.Type = Operator.OperatorType.Divide;
                    op.Value1 = int.Parse(content[1..]);
                }
                else if (content.Contains("->"))
                {
                    op.Type = Operator.OperatorType.Replace;
                    var parts = content.Split("->");
                    op.Value1 = int.Parse(parts[0]);
                    op.Value2 = int.Parse(parts[1]);
                }
                else if (content.StartsWith("o"))
                {
                    op.Type = Operator.OperatorType.Octal;
                }
                else if (content.StartsWith("b"))
                {
                    op.Type = Operator.OperatorType.Backspace;
                }
                else
                {
                    op.Type = Operator.OperatorType.Add;
                    op.Value1 = int.Parse(content);
                }
                operators.Add(op);
            }

            foreach (var op1 in operators)
            {
                var start = op1.Apply(0);
                if (!numbers.Contains(start))
                {
                    results.Add(start, $"[{op1}]");
                    numbers.Add(start);
                }
                foreach (var op2 in operators)
                {
                    start = op1.Apply(0);
                    start = op2.Apply(start);
                    if (!numbers.Contains(start))
                    {
                        results.Add(start, $"{op1}{op2}");
                        numbers.Add(start);
                    }
                    foreach (var op3 in operators)
                    {
                        start = op1.Apply(0);
                        start = op2.Apply(start);
                        start = op3.Apply(start);
                        if (numbers.Contains(start))
                            continue;
                      
                        results.Add(start, $"{op1}{op2}{op3}");
                        numbers.Add(start);
                    }
                }
            }

            foreach (var res in results.OrderBy(r => r.Key))
            {
                Console.WriteLine($"{res.Key}: {res.Value}");
            }

            Console.WriteLine($"Total value: {numbers.Sum()}. 8590 too low");

        }
        class Operator
        {
            public enum OperatorType
            {
                Add,
                Multiply,
                Divide,
                Replace,
                Octal,
                Backspace
            }

            public OperatorType Type { get; set; }
            public int Value1 { get; set; }
            public int Value2 { get; set; }

            public int Apply(int input)
            {
                switch (Type)
                {
                    case OperatorType.Add:
                        return input * 10 + Value1;
                    case OperatorType.Multiply:
                        return input * Value1;
                    case OperatorType.Divide:
                        return input / Value1;
                    case OperatorType.Replace:
                        return int.Parse(input.ToString().Replace(Value1.ToString(), Value2.ToString()));
                    case OperatorType.Octal:
                        var octal = Convert.ToString(input, 8);
                        return Convert.ToInt32(octal);
                    case OperatorType.Backspace:
                        var str = input.ToString();
                        if (str.Length == 1)
                            return 0;
                        var newStr = str.Substring(0, str.Length - 1);
                        return int.Parse(newStr);
                    default:
                        throw new NotImplementedException($"Operator {Type} not implemented");
                }
            }

            override public string ToString()
            {
                var content = Type switch
                {
                    OperatorType.Add => $"{Value1}",
                    OperatorType.Multiply => $"*{Value1}",
                    OperatorType.Divide => $"/{Value1}",
                    OperatorType.Replace => $"{Value1}->{Value2}",
                    OperatorType.Octal => $"oct",
                    OperatorType.Backspace => $"bksp",
                    _ => throw new NotImplementedException($"Operator {Type} not implemented"),
                };
                return $"[{content}]";
            }
        }

    }

}
