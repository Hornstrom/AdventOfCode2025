namespace AdventOfCode2025.Day3.Part2;

public class Part2
{
    private readonly string[] _data = File.ReadAllLines(@"Day3\data.txt");
    private readonly string[] _test = File.ReadAllLines(@"Day3\test.txt");

    public long Run()
    {
        var banks = new List<BatteryBank>();
        foreach (var bank in _test)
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
            batteryBank[i] = new Battery(bank[i]);
        }
        Joltage = FindMaxJoltage(batteryBank);
    }

    private long FindMaxJoltage(Battery[] batteryBank)
    {
        for (var i = 9; i >= 0; i--)
        {
            for (int j = 0; j < batteryBank.Length; j++)
            {
                if (batteryBank.Count(b => b.On) >= 12)
                {
                    break;
                }
                if (batteryBank[j].Joltage == i)
                {
                    batteryBank[j].On = true;
                }
            }
        }
        
        // ABove is a decent guess. Let us keep it for now.

        var aSwitchHappend = true;
        while (aSwitchHappend)
        {
            aSwitchHappend = false;
            for (var i = 0; i < batteryBank.Length; i++)
            {
                //var anyBatteriesAfterWithHigherJoltage
                var joltage = batteryBank[i].Joltage;
                
            }

        }

        var onBatteries = batteryBank.Where(b => b.On);
        var maxJoltString = "";
        foreach (var battery in onBatteries)
        {
            maxJoltString += battery.Joltage.ToString();
        }
        Console.WriteLine(maxJoltString);
        return long.Parse(maxJoltString);
    }
}

public class Battery(char i)
{
    public int Joltage = int.Parse(i.ToString());
    public bool On = false;
}