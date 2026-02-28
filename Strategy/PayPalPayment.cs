using Lab6.Interfaces;

namespace Lab6.Strategy;

public class PayPalPayment : IPaymentStrategy
{
    private readonly string _email;

    public PayPalPayment(string email) => _email = email;

    public void Pay(decimal amount)
    {
        Console.WriteLine($"[PayPal] Оплата {amount:N2} ₸");
        Console.WriteLine($"  Аккаунт: {_email}");
    }
}
