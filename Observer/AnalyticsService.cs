using Lab6.Interfaces;

namespace Lab6.Observer;

public class AnalyticsService : IObserver
{
    private readonly List<(string Currency, decimal Rate, DateTime Time)> _history = new();

    public void Update(string currency, decimal rate)
    {
        _history.Add((currency, rate, DateTime.Now));
        Console.WriteLine($"  [Аналитика] Записано изменение {currency}: {rate:F4} (всего: {_history.Count})");
    }

    public void PrintHistory()
    {
        Console.WriteLine("\n--- История изменений ---");
        foreach (var (c, r, t) in _history)
            Console.WriteLine($"  {t:HH:mm:ss} | {c,6} | {r:F4}");
    }
}
