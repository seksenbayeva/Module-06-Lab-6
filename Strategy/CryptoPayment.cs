using Lab6.Interfaces;

namespace Lab6.Strategy;

public class CryptoPayment : IPaymentStrategy
{
    private readonly string _wallet;
    private readonly string _currency;

    public CryptoPayment(string wallet, string currency = "BTC")
    {
        _wallet = wallet;
        _currency = currency;
    }

    public void Pay(decimal amount)
    {
        Console.WriteLine($"[Крипто] Оплата {amount:N2} ₸ в {_currency}");
        Console.WriteLine($"  Кошелёк: {_wallet[..6]}...{_wallet[^4..]}");
    }
}   