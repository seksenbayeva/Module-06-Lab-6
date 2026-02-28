using Lab6.Interfaces;

namespace Lab6.Strategy;

public class CreditCardPayment : IPaymentStrategy
{
    private readonly string _cardNumber;
    private readonly string _cardHolder;

    public CreditCardPayment(string cardNumber, string cardHolder)
    {
        _cardNumber = cardNumber;
        _cardHolder = cardHolder;
    }

    public void Pay(decimal amount)
    {
        Console.WriteLine($"[Банковская карта] Оплата {amount:N2} ₸");
        Console.WriteLine($"  Держатель: {_cardHolder}");
        Console.WriteLine($"  Карта: **** **** **** {_cardNumber[^4..]}");
    }
}
