using System.Diagnostics;

namespace AdventOfCode10.Aoc2026
{
    internal class Day04 : DayBase
    {
        internal void Run()
        {
            var input = GetInput("2026_04");

            var sw = new Stopwatch();
            sw.Start();
            var count = 0;
            foreach (var line in input)
            {
                var result = Test(line);
                //Console.WriteLine($"Line: {line} Result: {result}");
                count += result;
            }

            Console.WriteLine($"Count: {count}. {sw.ElapsedMilliseconds} ms");
            
            sw.Restart();
            count = 0;
            foreach (var line in input)
            {
                var result = Test2(line);
                //Console.WriteLine($"Line: {line} Result: {result}");
                count += result;
            }
            Console.WriteLine($"Count: {count}. {sw.ElapsedMilliseconds} ms");

            input = GetInput("2026_04");
            sw.Restart();
            var barcode = String.Join("", input);
            Console.WriteLine($"Barcode: {barcode}");
            count = Test2(barcode);
            Console.WriteLine($"Count: {count}. {sw.ElapsedMilliseconds} ms");
        }

        private int Test(string match)
        {
            var chars = match.Where(c => c != '?').Distinct().ToList();
            if (chars.Count == 0)
                return 1;

            var code = GetCode("", chars, match, match);
            return code.Length;
        }

        private string GetCode(string code, List<char> chars, string match, string shortest)
        {
            if (code.Length >= shortest.Length)
                return shortest;
            if (IsValid(code, match))
                return code;
            var nextMatch = match.Substring(code.Length, 1)[0];
            if (nextMatch != '?')
            {
                code += nextMatch;
                return GetCode(code, chars, match, shortest);
            }
            foreach (var c in chars)
            {
                var newCode = code + c;
                if (IsValid(newCode, match))
                {
                    shortest = newCode;
                }
                else
                {
                    var testCode = GetCode(newCode, chars, match, shortest);
                    if (testCode.Length < shortest.Length)
                        shortest = testCode;
                }
            }
            return shortest;
        }

        private bool IsValid(string code, string match)
        {
            if (code.Length == 0)
                return false;
            while (code.Length < match.Length)
                code += code;
            code = code[..match.Length];

            for (var i = 0; i < match.Length; i++)
            {
                if (match[i] == '?')
                    continue;
                if (code[i] != match[i])
                    return false;
            }
            return true;
        }

        private int Test2(string barcode)
        {
            var count = 1;
            while (true)
            {
                var code = new char[count];
                var chunks = barcode.Chunk(count);
                var found = true;
                foreach (var chunk in chunks)
                {
                    for (var i = 0; i < chunk.Length; i++)
                    {
                        var c = chunk[i];
                        if (c == '?')
                            continue;
                        if (code[i] != '\0' && code[i] != c)
                        {
                            found = false;
                            break;
                        }
                        code[i] = c;
                    }
                    if (!found)
                        break;
                }
                if (found)
                    break;
                count++;
            }
            return count;
        }

    }
}
