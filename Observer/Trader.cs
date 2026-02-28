using Lab6.Interfaces;

namespace Lab6.Observer;

public class Trader : IObserver
{
    private readonly string _name;
    private readonly decimal _buyAt;
    private readonly decimal _sellAt;

    public Trader(string name, decimal buyAt, decimal sellAt)
    {
        _name = name; _buyAt = buyAt; _sellAt = sellAt;
    }

    public void Update(string currency, decimal rate)
    {
        string action = rate < _buyAt ? "ПОКУПАЮ" :
                        rate > _sellAt ? "ПРОДАЮ" : "Жду";
        Console.WriteLine($"  [Трейдер {_name}] {currency} = {rate:F4} → {action}");
    }
}