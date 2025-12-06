namespace AdventOfCode2025.Day1.Part1;

public class Part1
{
    private readonly string[] _data = File.ReadAllLines(@"Day1\data.txt");

    public int Run()
    {
        var position = 50;
        var numberOfTimesPointingToZero = 0;
        Console.WriteLine("The dial starts by pointing at 50.");
        foreach (var line in _data)
        {
            var rotation = line.Substring(0, 1);
            var number = int.Parse(line.Substring(1));

            if (rotation == "R")
            {
                position += number;
            }
            if (rotation == "L")
            {
                position -= number;
            }

            while (position < 0)
            {
                position += 100;
            }
            position %= 100;
            Console.WriteLine($"The dial is rotated {line} to point at {position}.");

            if (position == 0)
            {
                numberOfTimesPointingToZero++;
            }
        }
        return numberOfTimesPointingToZero;
    }
}