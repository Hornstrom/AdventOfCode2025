using System.Text.RegularExpressions;

namespace AdventOfCode2025.Day7.Part2;

public class Part2
{
    private readonly string[] _data = File.ReadAllLines(@"Day7\data.txt");
    private readonly string[] _test = File.ReadAllLines(@"Day7\test.txt");

    public long Run()
    {
        var dataSource = _data;
        var tachyonMap = new TachyonMapNode[dataSource[0].Length, dataSource.Length];

        var startX = 0;
        var startY = 0;
        for (int y = 0; y < dataSource.Length; y++)
        {
            for (int x = 0; x < dataSource[0].Length; x++)
            {
                tachyonMap[x,y] = new TachyonMapNode(dataSource[y][x]);
                if (tachyonMap[x, y].C == 'S')
                {
                    startX = x;
                    startY = y;
                }
            }
        }

        long pathSum = 0;
        RunBeam(tachyonMap);
        for (var x = 0; x < tachyonMap.GetLength(0); x++)
        {
            pathSum += tachyonMap[x, tachyonMap.GetLength(1)-1].Touched;
        }
        return pathSum;
    }

    public void RunBeam(TachyonMapNode[,] tachyonMap, int startX, int startY)
    {
        
        tachyonMap[startX, startY].C = '|';

        if (startY == tachyonMap.GetLength(1) - 1)
        {
            tachyonMap[startX, startY].Touched++;
            return;
        }

        // Console.WriteLine($"Start X: {startX}, Start Y: {startY}");
     
        if (tachyonMap[startX, startY + 1].C == '.' || tachyonMap[startX, startY + 1].C == '|')
        {
            RunBeam(tachyonMap, startX, startY + 1);
        }

        if (tachyonMap[startX, startY + 1].C == '^')
        {
            RunBeam(tachyonMap, startX - 1, startY + 1);
            RunBeam(tachyonMap, startX+1, startY + 1);
        }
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
                    if (tachyonMap[x, y].C == 'S')
                    {
                        tachyonMap[x, y].Touched++;
                    }
                    
                    if (tachyonMap[x, y + 1].C == '|' || tachyonMap[x, y + 1].C == '.')
                    {
                        tachyonMap[x, y + 1].C = '|';
                        tachyonMap[x, y + 1].Touched += tachyonMap[x, y].Touched;
                    }

                    if (tachyonMap[x, y + 1].C == '^')
                    {
                        if (x - 1 >= 0)
                        {
                            // nrOfSplits++;
                            tachyonMap[x - 1, y + 1].C = '|';
                            tachyonMap[x - 1, y + 1].Touched += tachyonMap[x, y].Touched;
                        }
                        
                        if (x + 1 < tachyonMap.GetLength(0))
                        {
                            nrOfSplits++;
                            tachyonMap[x + 1, y + 1].C = '|';
                            tachyonMap[x + 1, y + 1].Touched += tachyonMap[x, y].Touched;
                        }
                    }
                }
                tachyonMap[x, y].Print();
            }
            Console.WriteLine();
            
        }
        return nrOfSplits;
    }

    public void PrintMap(TachyonMapNode[,] tachyonMap, int? resetAboveY = null)
    {
        Console.WriteLine("Map print:");
        for (var y = 0; y < tachyonMap.GetLength(1); y++)
        {
            for (int x = 0; x < tachyonMap.GetLength(0); x++)
            {
                if (resetAboveY.HasValue && y >= resetAboveY)
                {
                    tachyonMap[x, y].ResetChar();
                }
                tachyonMap[x, y].Print();
            }
            Console.WriteLine();
        }
        Console.WriteLine();
    }
    
    

    
}

public class TachyonMapNode(char c)
{
    public char C = c;
    public bool LeftPathTaken = false;
    public bool RightPathTaken = false;
    public long Touched = 0;
    private char _c = c;

    public bool IsBeam()
    {
        return C == '|';
    }

    public void Print()
    {
        if (Touched > 0)
        {
            Console.Write(Touched);
            return;
        }
        Console.Write(C);
    }

    public void ResetChar()
    {
        C = _c;
    }
    
    public void ResetPaths()
    {
        LeftPathTaken = false;
        RightPathTaken = false;
    }
    
}