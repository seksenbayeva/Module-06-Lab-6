using Lab6.Interfaces;

namespace Lab6.Observer;

public class CurrencyExchange : ISubject
{
    private readonly List<IObserver> _observers = new();

    public void Subscribe(IObserver observer)
    {
        _observers.Add(observer);
        Console.WriteLine($"  [Биржа] Подписан: {observer.GetType().Name}");
    }

    public void Unsubscribe(IObserver observer)
    {
        _observers.Remove(observer);
        Console.WriteLine($"  [Биржа] Отписан: {observer.GetType().Name}");
    }

    public void Notify(string currency, decimal rate)
    {
        foreach (var o in _observers)
            o.Update(currency, rate);
    }

    public void SetRate(string currency, decimal rate)
    {
        Console.WriteLine($"\n[Биржа] {currency} = {rate:F4} тг.");
        Notify(currency, rate);
    }
}
