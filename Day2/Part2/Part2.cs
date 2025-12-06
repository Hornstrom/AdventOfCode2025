namespace AdventOfCode2025.Day2.Part2;

public class Part2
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
            var idArray = i.ToString().ToCharArray();

            for (var j = 0; j < idArray.Length/2; j++)
            {
                var stringToCompare = idString.Substring(0, j+1);
                var tempString = idString.Replace(stringToCompare, "");
                if (tempString.Length == 0)
                {
                    sum += i;
                    break;
                }
            }
        }
        return sum;
    }
}