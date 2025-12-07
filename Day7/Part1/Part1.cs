using System.Text.RegularExpressions;

namespace AdventOfCode2025.Day7.Part1;

public class Part1
{
    private readonly string[] _data = File.ReadAllLines(@"Day7\data.txt");
    private readonly string[] _test = File.ReadAllLines(@"Day7\test.txt");

    public long Run()
    {
        var dataSource = _data;
        var tachyonMap = new TachyonMapNode[dataSource[0].Length, dataSource.Length];

        for (int y = 0; y < dataSource.Length; y++)
        {
            for (int x = 0; x < dataSource[0].Length; x++)
            {
                tachyonMap[x,y] = new TachyonMapNode(dataSource[y][x]);
            }
        }
        
        return RunBeam(tachyonMap);
    }

    public long RunBeam(TachyonMapNode[,] tachyonMap)
    {
        var nrOfSplits = 0;
        for (var y = 0; y < tachyonMap.GetLength(1) - 1; y++)
        {
            for (var x = 0; x < tachyonMap.GetLength(0); x++)
            {
                if (tachyonMap[x, y].C == 'S' || tachyonMap[x, y].C == '|')
                {
                    if (tachyonMap[x, y + 1].C == '.')
                    {
                        tachyonMap[x, y + 1].C = '|';
                    }

                    if (tachyonMap[x, y + 1].C == '^')
                    {
                        if (x - 1 >= 0 && tachyonMap[x - 1, y + 1].C != '|')
                        {
                            // nrOfSplits++;
                            tachyonMap[x - 1, y + 1].C = '|';
                        }
                        
                        if (x + 1 < tachyonMap.GetLength(0) && tachyonMap[x + 1, y + 1].C != '|')
                        {
                            nrOfSplits++;
                            tachyonMap[x + 1, y + 1].C = '|';
                        }
                    }
                }
                tachyonMap[x, y].Print();
            }
            Console.WriteLine();
            
        }
        return nrOfSplits;
    }
    
    

    
}

public class TachyonMapNode(char c)
{
    public char C = c;

    public bool IsBeam()
    {
        return C == '|';
    }

    public void Print()
    {
        Console.Write(C);
    }
}