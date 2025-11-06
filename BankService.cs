namespace AvtoMMC;
public class BankService
{
    public int Balance { get; set; } = 100000;

    public void ShowBalance()
    {
        Console.WriteLine($"Bank Hesabinin Balansi: {Balance}$");
    }
}
