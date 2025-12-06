namespace AdventOfCode2025.Day4.Part2;

public class Part2
{
    private readonly string[] _data = File.ReadAllLines(@"Day4\data.txt");
    private readonly string[] _test = File.ReadAllLines(@"Day4\test.txt");

    public long Run()
    {
        var map = MapDecoratingRoom(_data);
        var accessableRolls = 0;
        var previousAmountOfRolls = -1;
        while (previousAmountOfRolls < accessableRolls)
        {
            previousAmountOfRolls = accessableRolls;
            SetWhichRollsCanBeAccessed(map);
            foreach (var mapSpace in map)
            {
                if (mapSpace.CanBeAccessed)
                {
                    accessableRolls++;
                    mapSpace.C = '.';
                    mapSpace.ContainsRoll = false;
                    mapSpace.CanBeAccessed = false;
                }
            }
            
        }
        

        return accessableRolls;
    }

    private MapSpace[,] MapDecoratingRoom(string[] data)
    {
        var map = new MapSpace[data[0].Length, data.Length];

        for (int y = 0; y < data.Length; y++)
        {
            for (int x = 0; x < data[0].Length; x++)
            {
                map[x, y] = new MapSpace(data[y][x]);
            }
        }

        return map;
    }

    private void SetWhichRollsCanBeAccessed(MapSpace[,] map)
    {
        for (var y = 0; y < map.GetLength(1); y++)
        {
            for (var x = 0; x < map.GetLength(0); x++)
            {
                if (map[x, y].ContainsRoll)
                {
                    var surroundingRolls = 0;
                    for (var x2 = x - 1; x2 <= x + 1; x2++)
                    {
                        for (var y2 = y - 1; y2 <= y + 1; y2++)
                        {
                            if (x2 < 0 || x2 > map.GetLength(0) - 1 || y2 < 0 || y2 > map.GetLength(1) - 1)
                            {
                                continue;
                            }

                            if (map[x2, y2].ContainsRoll)
                            {
                                surroundingRolls++;
                            }
                        }
                    }

                    if (surroundingRolls <= 4)
                    {
                        map[x, y].CanBeAccessed = true;
                    }
                }

                // Console.Write(map[x, y].CanBeAccessed ? 'x' : map[x, y].C);
            }
            // Console.WriteLine();
        }
    }
}

public class MapSpace(char c)
{
    public bool ContainsRoll = c == '@';
    public bool CanBeAccessed;
    public char C = c;
}