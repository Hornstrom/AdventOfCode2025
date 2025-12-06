namespace AdventOfCode2025.Day5.Part1;

public class Part1
{
    private readonly string[] _data = File.ReadAllLines(@"Day5\data.txt");
    private readonly string[] _test = File.ReadAllLines(@"Day5\test.txt");

    public long Run()
    {
        var ranges = new List<IngredientRange>();
        var freshIds = new List<long>();
        foreach (var line in _data)
        {
            if (line.Contains("-"))
            {
                var range = line.Split('-');
                ranges.Add(new IngredientRange(long.Parse(range[0]), long.Parse(range[1])));
            }
        }

        foreach (var line in _data)
        {
            if (long.TryParse(line, out var id))
            {
                // var isFresh = false;
                foreach (var ingredientRange in ranges)
                {
                    if (ingredientRange.IsInRange(id))
                    {
                        freshIds.Add(id);
                        break;
                    }
                }
            }
        }
        return freshIds.Count;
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