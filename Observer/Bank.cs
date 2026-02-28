using Lab6.Interfaces;

namespace Lab6.Observer;

public class Bank : IObserver
{
    private readonly string _name;
    private readonly decimal _margin;

    public Bank(string name, decimal margin = 0.02m)
    {
        _name = name; _margin = margin;
    }

    public void Update(string currency, decimal rate)
    {
        decimal clientRate = rate * (1 + _margin);
        Console.WriteLine($"  [Банк {_name}] Курс {currency} для клиентов: {clientRate:F4} тг.");
    }
}