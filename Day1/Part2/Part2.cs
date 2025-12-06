namespace AdventOfCode2025.Day1.Part2;

public class Part2
{
    private readonly string[] _data = File.ReadAllLines(@"Day1\data.txt");
    private readonly string[] _test = File.ReadAllLines(@"Day1\test.txt");

    public int Run()
    {
        var position = 50;
        var numberOfTimesPointingToZero = 0;
        Console.WriteLine("The dial starts by pointing at 50.");
        foreach (var line in _test)
        {
            var skipOne = position == 0;
            var rotation = line.Substring(0, 1);
            var number = int.Parse(line.Substring(1));
            var numberOfTimesPointingToZeroDuringRotation = 0;

            if (rotation == "R")
            {
                position += number;
                while (position >= 100)
                {
                    position -= 100;
                    Console.WriteLine("0");
                    numberOfTimesPointingToZero++;
                }
                
            }
            if (rotation == "L")
            {
                position -= number;
                while (position < 0)
                {
                    if (!skipOne)
                    {
                        numberOfTimesPointingToZero++;
                        Console.WriteLine("0");
                    }
                    skipOne = false;
                    
                    position += 100;
                }
                if (position == 0)
                {
                    numberOfTimesPointingToZero++;
                    Console.WriteLine("0");
                }
            }
            
            // if (position == 0)
            // {
            //     numberOfTimesPointingToZero++;
            //     Console.WriteLine("0");
            // }

            Console.WriteLine($"The dial is rotated {line} to point at {position}.");
            
        }
        return numberOfTimesPointingToZero;
    }
}