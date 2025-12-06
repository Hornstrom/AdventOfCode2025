namespace AdventOfCode2025.Day3.Part1;

public class Part1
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
    public int Joltage;

    public BatteryBank(string bank)
    {
        Joltage = FindMaxJoltage(bank);
    }

    private int FindMaxJoltage(string bank)
    {
        var maxDigit = 0;
        var positionOfMaxDigit = 0;
        for(var i=0; i<bank.Length-1; i++)
        {
            var digit = int.Parse(bank.Substring(i, 1));
            if (digit > maxDigit)
            {
                maxDigit = digit;
                positionOfMaxDigit = i;
            }
        }

        var maxSecondDigit = 0;
        
        for(var i=positionOfMaxDigit+1; i<bank.Length; i++)
        {
            var digit = int.Parse(bank.Substring(i, 1));
            if (digit > maxSecondDigit)
            {
                maxSecondDigit = digit;
            }
        }
        
        var maxDigitString = maxDigit.ToString();
        var maxSecondDigitString = maxSecondDigit.ToString();
        
        Console.WriteLine($"Battery bank {bank} has max joltage {maxDigit}{maxSecondDigit}.");
        
        return int.Parse(maxDigitString + maxSecondDigitString);
    }
}