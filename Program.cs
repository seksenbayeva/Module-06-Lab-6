using Lab6.Interfaces;
using Lab6.Observer;
using Lab6.Strategy;

Console.OutputEncoding = System.Text.Encoding.UTF8;

// === СТРАТЕГИЯ ===
Console.WriteLine("** ПАТТЕРН СТРАТЕГИЯ — Оплата **\n");

var context = new PaymentContext(new CreditCardPayment("4111111111111234", "Нурали Сыдыков"));
context.ExecutePayment(1500m);

context.SetStrategy(new PayPalPayment("nurali@mail.com"));
context.ExecutePayment(750m);

context.SetStrategy(new CryptoPayment("1A2b3C4d5E6f7G8h9I0jKLMN", "ETH"));
context.ExecutePayment(200m);

// Выбор пользователем
Console.Write("\nВыберите способ оплаты (card / paypal / crypto): ");
string input = Console.ReadLine()?.Trim().ToLower() ?? "card";

IPaymentStrategy strategy = input switch
{
    "paypal" => new PayPalPayment("user@example.com"),
    "crypto" => new CryptoPayment("3FZbgi29cpjq2GjdwV8eyHuJJnkLtktZc5"),
    _ => new CreditCardPayment("5555555555554444", "Асем Тулегенова")
};

new PaymentContext(strategy).ExecutePayment(3000m);


// НАБЛЮДАТЕЛЬ
Console.WriteLine("\n** ПАТТЕРН НАБЛЮДАТЕЛЬ — Курс валют **\n");

var exchange = new CurrencyExchange();
var trader = new Trader("Алтынай", buyAt: 85m, sellAt: 95m);
var bank = new Bank("Банк Центр Кредит", margin: 0.025m);
var analytics = new AnalyticsService();

exchange.Subscribe(trader);
exchange.Subscribe(bank);
exchange.Subscribe(analytics);

exchange.SetRate("USD", 88.50m);
exchange.SetRate("EUR", 96.20m);
exchange.SetRate("USD", 83.10m);

Console.WriteLine();
exchange.Unsubscribe(bank);
exchange.SetRate("USD", 91.75m);

analytics.PrintHistory();