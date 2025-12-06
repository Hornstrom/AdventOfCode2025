using System.Text.RegularExpressions;

namespace AdventOfCode2025.Day6.Part2;

public class Part2
{
    private readonly string[] _data = File.ReadAllLines(@"Day6\data.txt");
    private readonly string[] _test = File.ReadAllLines(@"Day6\test.txt");

    public long Run()
    {
        var dataSource = _test;

        var newNumbers = false;
        for (int i = 0; i < dataSource[0].Length; i++)
        {
            
            if (dataSource[4][i] == ' ') continue;
            for (int j = 0; j < dataSource.Length - 1; j++)
            {
                number1 = dataSource[0][i] == ' ' ? "" : dataSource[0][i].ToString();
                var number2 = dataSource[0][i] == ' ' ? "" : dataSource[1][i].ToString();
                var number3 = dataSource[0][i] == ' ' ? "" : dataSource[2][i].ToString();
                var number4 = dataSource[0][i] == ' ' ? "" : dataSource[3][i].ToString();    
            }
            
        }
        
        
        var operationRegex = new Regex("[+*]");
        var operations = operationRegex.Matches(dataSource[^1]);;

        long sum = 0;
        for (int i = 0; i < numbers1.Count; i++)
        {
            if (operations[i].Value == "+")
            {
                sum += long.Parse(numbers1[i].Value) + long.Parse(numbers2[i].Value) + long.Parse(numbers3[i].Value);
            }
            if (operations[i].Value == "*")
            {
                sum += long.Parse(numbers1[i].Value) * long.Parse(numbers2[i].Value) * long.Parse(numbers3[i].Value);
            }
        }
        
        return sum;
    }

    
}