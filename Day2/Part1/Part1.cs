namespace AdventOfCode2025.Day2.Part1;

public class Part1
{
    private readonly string[] _data = File.ReadAllLines(@"Day2\data.txt");
    private readonly string[] _test = File.ReadAllLines(@"Day2\test.txt");

    public long Run()
    {
        var data = _data[0].Split(',');
        var productRanges = new List<ProductRange>();
        foreach (var s in data)
        {
            productRanges.Add(new ProductRange(long.Parse(s.Split('-')[0]), long.Parse(s.Split('-')[1])));
        }
        return productRanges.Sum(pr => pr.InvalidProductIdSum());
    }
}

public class ProductRange
{
    private long _start;
    private long _end;
    
    public ProductRange(long start, long end)
    {
        _start = start;
        _end = end;
    }
    
    public long InvalidProductIdSum()
    {
        long sum = 0;
        for (var i = _start; i <= _end; i++)
        {
            var idString = i.ToString();
            if (idString.Length % 2 == 1)
            {
                continue;
            }

            var firstPart = idString.Substring(0, idString.Length / 2);
            var secondPart = idString.Substring(idString.Length / 2);
            
            if (firstPart[0] == '0' || secondPart[0] == '0')
            {
                continue;
            }
            
            var firstPartInt = long.Parse(firstPart);
            var secondPartInt = long.Parse(secondPart);
            
            if (firstPartInt == secondPartInt)
            {
                sum += i;
                Console.WriteLine($"{i} is an invalid id. Adding to sum.");
            }
        }
        return sum;
    }
}