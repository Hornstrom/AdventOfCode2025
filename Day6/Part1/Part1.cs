using System.Text.RegularExpressions;

namespace AdventOfCode2025.Day6.Part1;

public class Part1
{
    private readonly string[] _data = File.ReadAllLines(@"Day6\data.txt");
    private readonly string[] _test = File.ReadAllLines(@"Day6\test.txt");

    public long Run()
    {
        var dataSource = _data;

        var digitRegex = new Regex("[0-9]+");
        var numbers1 = digitRegex.Matches(dataSource[0]);
        var numbers2 = digitRegex.Matches(dataSource[1]);
        var numbers3 = digitRegex.Matches(dataSource[2]);
        var numbers4 = digitRegex.Matches(dataSource[3]);
        
        var operationRegex = new Regex("[+*]");
        var operations = operationRegex.Matches(dataSource[4]);

        long sum = 0;
        for (int i = 0; i < numbers1.Count; i++)
        {
            if (operations[i].Value == "+")
            {
                sum += long.Parse(numbers1[i].Value) + long.Parse(numbers2[i].Value) + long.Parse(numbers3[i].Value) + long.Parse(numbers4[i].Value);
            }
            if (operations[i].Value == "*")
            {
                sum += long.Parse(numbers1[i].Value) * long.Parse(numbers2[i].Value) * long.Parse(numbers3[i].Value) * long.Parse(numbers4[i].Value);
            }
        }
        
        return sum;
    }

    
}