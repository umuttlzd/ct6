namespace ConsoleApp46;

public class CardPayment : IPayment
{
    double kassaMeblegi=0;

    public void Pay(double amount)
    {
        Console.WriteLine($"Odenis cardla qebul olundu:{amount}");
        kassaMeblegi += amount;
    }
    public void GetPaymentInfo()
    {
        Console.WriteLine($"Card-la qebul olunan kassadaki mebleg:{kassaMeblegi}");
    }
}

