namespace AdventOfCode2025.Day5.Part2;

public class Part2
{
    private readonly string[] _data = File.ReadAllLines(@"Day5\data.txt");
    private readonly string[] _test = File.ReadAllLines(@"Day5\test.txt");

    public long Run()
    {
        var ranges = new List<IngredientRange>();
        var freshIds = new List<long>();
        foreach (var line in _test)
        {
            if (line.Contains("-"))
            {
                var range = line.Split('-');
                ranges.Add(new IngredientRange(long.Parse(range[0]), long.Parse(range[1])));
            }
        }

        var min = ranges.Min(r => r.Start);

        var megaRanges = new List<IngredientRange>();
        var minRange = ranges.First(r => r.Start == min);
        megaRanges.Add(minRange);
        
        foreach (var range in ranges)
        {
            var inMegaRanges = false;
            foreach (var megaRange in megaRanges)
            {
                if (range.IsInRange(megaRange.Start) && range.End > megaRange.End)
                {
                    megaRange.End = range.End;
                    inMegaRanges = true;
                    break;
                }
                if (range.IsInRange(megaRange.Start) && range.IsInRange(megaRange.End))
                {
                    
                    inMegaRanges = true;
                    break;
                }
                if (range.IsInRange(megaRange.End) && range.Start < megaRange.Start)
                {
                    megaRange.Start = range.Start;
                    inMegaRanges = true;
                    break;
                }
            }

            if (!inMegaRanges)
            {
                megaRanges.Add(range);
            }
        }

        long freshIdSum = 0;
        foreach (var megaRange in megaRanges)
        {
            freshIdSum += megaRange.End - megaRange.Start;
        }
        
        foreach (var megaRange in megaRanges)
        {
            freshIdSum += megaRange.End - megaRange.Start;
        }
        return freshIdSum;
    }

    public class IngredientRange(long start, long end)
    {
        public long Start = start;
        public long End = end;

        public bool IsInRange(long id)
        {
            return id >= Start && id <= End;
        }
        
    }
}