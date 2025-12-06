namespace AdventOfCode2025.Day5.Part2;

public class Part2
{
    private readonly string[] _data = File.ReadAllLines(@"Day5\data.txt");
    private readonly string[] _test = File.ReadAllLines(@"Day5\test.txt");

    public long Run()
    {
        var ranges = new List<IngredientRange>();
        foreach (var line in _data)
        {
            if (line.Contains("-"))
            {
                var range = line.Split('-');
                ranges.Add(new IngredientRange(long.Parse(range[0]), long.Parse(range[1])));
            }
        }

        while (true)
        {
            var nrOfRangesBeforeMerge = ranges.Count;
            
            foreach (var range in ranges)
            {
                var overlappingRange =
                    ranges.FirstOrDefault(r => 
                        (r.IsInRange(range.Start) || r.IsInRange(range.End)) 
                        && r != range
                        && r.MarkedForDeletion == false);
                if (overlappingRange != null)
                {
                    overlappingRange.MarkedForDeletion = false;
                    overlappingRange.Start = Math.Min(range.Start, overlappingRange.Start);
                    overlappingRange.End = Math.Max(range.End, overlappingRange.End);
                    range.MarkedForDeletion = true;
                }
            }
            
            ranges.RemoveAll(r => r.MarkedForDeletion);
            var nrOfRangesAfterMerge = ranges.Count;
            
            if (nrOfRangesAfterMerge == nrOfRangesBeforeMerge)
            {
                break;
            }
        }

        long freshIdSum = 0;
        foreach (var range in ranges)
        {
            freshIdSum += range.End - range.Start + 1;
        }
        
        return freshIdSum;
    }

    public class IngredientRange(long start, long end)
    {
        public long Start = start;
        public long End = end;
        public bool MarkedForDeletion;

        public bool IsInRange(long id)
        {
            return id >= Start && id <= End;
        }
        
    }
}