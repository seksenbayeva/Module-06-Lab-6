namespace Lab6.Interfaces;

public interface ISubject
{
    void Subscribe(IObserver observer);
    void Unsubscribe(IObserver observer);
    void Notify(string currency, decimal rate);
}
