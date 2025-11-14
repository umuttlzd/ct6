namespace ConsoleApp46;

public class CashPayment : IPayment
{
    double kassaMeblegi=0;

    public void Pay(double amount)
    {
        Console.WriteLine($"Odenis negd qebul olundu:{amount}");
        kassaMeblegi += amount;
    }
    public void GetPaymentInfo()
    {
        Console.WriteLine($"Negd qebul olunan kassadaki mebleg:{kassaMeblegi}");
    }
}
