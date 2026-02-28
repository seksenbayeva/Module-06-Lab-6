using Lab6.Interfaces;

namespace Lab6.Strategy;

public class PaymentContext
{
    private IPaymentStrategy _strategy;

    public PaymentContext(IPaymentStrategy strategy) => _strategy = strategy;

    public void SetStrategy(IPaymentStrategy strategy)
    {
        _strategy = strategy;
        Console.WriteLine("  Способ оплаты изменён.");
    }

    public void ExecutePayment(decimal amount)
    {
        Console.WriteLine($"\n>>> Оплата на сумму {amount:N2} ₸...");
        _strategy.Pay(amount);
    }
}
