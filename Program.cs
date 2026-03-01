//1
public interface IPaymentStrategy
{
    void Pay(decimal amount);
}
public class CreditCardPayment : IPaymentStrategy
{
    string num;
    string owner;
    public CreditCardPayment(string num, string owner)
    {
        this.num = num;
        this.owner = owner;
    }
    public void Pay(decimal amount)
    {
        Console.WriteLine($"credit card: {amount} deneg");
        Console.WriteLine($"{num}, {owner}");
    }
}
public class PayPalPayment : IPaymentStrategy
{
    string email;
    public PayPalPayment(string email)
    {
        this.email = email;
    }
    public void Pay(decimal amount)
    {
        Console.WriteLine($"paypal: {amount} deneg");
        Console.WriteLine($"{email}");
    }
}
public class CryptoPayment : IPaymentStrategy
{
    string wallet;
    public CryptoPayment(string wallet)
    {
        this.wallet = wallet;
    }
    public void Pay(decimal amount)
    {
        Console.WriteLine($"kripta: {amount} deneg");
        Console.WriteLine($"{wallet}");
    }
}
public class PaymentContext
{
    IPaymentStrategy strategy;
    public void SetStrategy(IPaymentStrategy strategy)
    {
        this.strategy = strategy;
    }
    public void ExecutePayment(decimal amount)
    {
        strategy.Pay(amount);
    }
}

//2
public interface IObserver
{
    void Update(string currency, decimal kurs);
}
public interface ISubject
{
    void Attach(IObserver observer);
    void Detach(IObserver observer);
    void Notify(string currency, decimal kurs);
}
public class CurrencyExchange : ISubject
{
    List<IObserver> observers = new List<IObserver>();
    decimal kurs;
    public void Attach(IObserver observer)
    {
        observers.Add(observer);
    }
    public void Detach(IObserver observer)
    {
        observers.Remove(observer);
    }
    public void SetRate(string currency, decimal kurs)
    {
        this.kurs = kurs;
        Notify(currency, kurs);
    }
    public void Notify(string currency, decimal kurs)
    {
        foreach (var observer in observers)
        {
            observer.Update(currency, kurs);
        }
    }
}
public class Bank : IObserver
{
    public void Update(string currency, decimal kurs)
    {
        Console.WriteLine($"bank: new kurs {currency}: {kurs}");
    }
}
public class KaspiApp : IObserver
{
    public void Update(string currency, decimal rate)
    {
        Console.WriteLine($"kaspi: new kurs {currency}: {rate}. syuda vstavlyaem spam s kaspi magazina");
    }
}
public class Kapitalist : IObserver
{
    public void Update(string currency, decimal rate)
    {
        if (rate > 500)
            Console.WriteLine($"kapitalist: ({rate}): prodat' den'gi");
        else
            Console.WriteLine($"kapitalist ({rate}): investiruem v den'gi");
    }
}

//main
class Program
{
    static void Main()
    {
        //1
        Console.WriteLine("summa oplaty:");
        decimal amount = decimal.Parse(Console.ReadLine());
        Console.WriteLine("sposob oplaty:");
        Console.WriteLine("1 - credit card");
        Console.WriteLine("2 - paypal");
        Console.WriteLine("3 - kripta");
        string c = Console.ReadLine();
        PaymentContext context = new PaymentContext();
        switch (c)
        {
            case "1":
                context.SetStrategy(new CreditCardPayment("1234-5678-9999-0000", "dilshut"));
                break;
            case "2":
                context.SetStrategy(new PayPalPayment("sembaew2014@gmail.com"));
                break;
            case "3":
                context.SetStrategy(new CryptoPayment("zdes dolzhen byt' kripto kowelek"));
                break;
            default:
                Console.WriteLine("oshibka");
                return;
        }
        context.ExecutePayment(amount);
        Console.WriteLine();

        //2
        CurrencyExchange exchange = new CurrencyExchange();
        IObserver bank = new Bank();
        IObserver mobile = new KaspiApp();
        IObserver pig = new Kapitalist();

        exchange.Attach(bank);
        exchange.Attach(mobile);
        exchange.Attach(pig);

        Console.WriteLine("kurs dollara:");
        exchange.SetRate("USD", 480);
        Console.WriteLine();
        Console.WriteLine("detaching bank");
        exchange.Detach(mobile);
        Console.WriteLine();
        Console.WriteLine("kurs dollara:");
        exchange.SetRate("USD", 520);
    }
}
