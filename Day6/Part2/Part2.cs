using System.Text.RegularExpressions;

namespace AdventOfCode2025.Day6.Part2;

public class Part2
{
    private readonly string[] _data = File.ReadAllLines(@"Day6\data.txt");
    private readonly string[] _test = File.ReadAllLines(@"Day6\test.txt");

    public long Run()
    {
        var dataSource = _data;

        var numberWorkingString = "";
        
        var operationRegex = new Regex("[+*]");
        var operations = operationRegex.Matches(dataSource[^1]);

        var problems = new List<MathProblem>();
        
        for (int i = 0; i < dataSource[0].Length; i++)
        {
            var operationsLine = dataSource[^1];
            if (operationsLine[i] != '+' && operationsLine[i] != '*')
            {
                continue;
            }
            if (operationsLine[i] == '+' || operationsLine[i] == '*')
            {
                var mathProblem = new MathProblem(operationsLine[i]);
                var indexOfNextPlusOperator = operationsLine.IndexOf('+', i+1);
                var indexOfNextTimesOperator = operationsLine.IndexOf('*', i+1);

                if (indexOfNextPlusOperator == -1)
                {
                    indexOfNextPlusOperator = operationsLine.Length;
                }

                if (indexOfNextTimesOperator == -1)
                {
                    indexOfNextTimesOperator = operationsLine.Length;
                }

                var indexOfNextOperator = Math.Min(indexOfNextPlusOperator, indexOfNextTimesOperator);
                                

                for (var j = i; j < indexOfNextOperator; j++)
                {
                    for (var line = 0; line < dataSource.Length - 1; line++)
                    {
                        numberWorkingString += dataSource[line][j] == ' ' ? "" : dataSource[line][j].ToString();    
                    }
                    if (long.TryParse(numberWorkingString, out var workingNumber))
                    {
                        mathProblem.Numbers.Add(workingNumber);
                    }

                    numberWorkingString = "";
                }
                problems.Add(mathProblem);
            }
            
        }
  
        long sum = 0;
        foreach (var mathProblem in problems)
        {
            if (mathProblem.Operation == '+')
            {
                foreach (var number in mathProblem.Numbers)
                {
                    sum += number;
                }
            }
            if (mathProblem.Operation == '*')
            {
                long factor = 1;
                foreach (var number in mathProblem.Numbers)
                {
                    factor *= number;
                }
                sum += factor;
            }    
        }
        
        return sum;
    }

    public class MathProblem(char c)
    {
        public char Operation = c;
        public List<long> Numbers = new List<long>();
    }
}