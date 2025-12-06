namespace AdventOfCode2025.Day3.Part2;

public class Part2
{
    private readonly string[] _data = File.ReadAllLines(@"Day3\data.txt");
    private readonly string[] _test = File.ReadAllLines(@"Day3\test.txt");

    public long Run()
    {
        var banks = new List<BatteryBank>();
        foreach (var bank in _data)
        {
            banks.Add(new BatteryBank(bank));
        }
        return banks.Sum(b => b.Joltage);
    }
    
    
}

public class BatteryBank
{
    public long Joltage;

    public BatteryBank(string bank)
    {
        var batteryBank = new Battery[bank.Length];
        for (int i = 0; i < bank.Length; i++)
        {
            batteryBank[i] = new Battery(bank[i], i);
        }
        Joltage = FindMaxJoltage(batteryBank);
    }

    private long FindMaxJoltage(Battery[] batteryBank)
    {
        var startPosition = 0;
        for (var i = 11; i >= 0; i--)
        {
            var reducedBank = batteryBank[startPosition..^i]; 
            var battery = reducedBank.Where(b => b.On == false).OrderByDescending(b => b.Joltage).First();
            startPosition = battery.Index + 1;
            
            // Are there higher numbers on to the right? Then look for the rightemost battery
            var reducedBank2 = batteryBank[startPosition..];
            if (reducedBank2.Any(b => b.On && b.Joltage > battery.Joltage))
            {
                var battery2 = reducedBank2.Where(b => b.On == false).OrderBy(b => b.Joltage).Last();
                battery2.On = true;
            }
            else
            {
                battery.On = true;    
            }

            // foreach (var battery1 in batteryBank)
            // {
            //     battery1.Print();
            // }
            // Console.WriteLine();
        }

        var joltageString = "";
        foreach (var battery in batteryBank.Where(b => b.On))
        {
            joltageString += battery.Joltage;
        }
        Console.WriteLine(joltageString);
        return long.Parse(joltageString);
    }
}

public class Battery(char i, int index)
{
    public int Joltage = int.Parse(i.ToString());
    public bool On = false;
    public int Index = index;

    public void Print()
    {
        if (On)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
        }
        Console.Write($"{Joltage}");
        Console.ResetColor();
    }
}