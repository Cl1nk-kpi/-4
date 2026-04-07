
abstract class TransportTicket
{
    private readonly string Code;
    private string Name;
    private int Price;
    public static int Count = 0;
    public TransportTicket(string code, string name, int price)
    {
        Code = code;
        Name = name;
        Price = price;
        Count++;
    }

    public int GetPrice()
    {
        return Price;
    }

    public virtual string GetInfo()
    {
        return($"Код:  {Code}  , Назва:  {Name}   , Ціна: {Price}");
    }

    public bool IsExpensive()
    {
        if (Price > 100)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}

class SingleRide : TransportTicket
{
    private string TransportType;
    public SingleRide(string code, string name, int price, string transport) : base(code, name, price)
    {
        TransportType = transport;
    }

    public override string GetInfo()
    {
        return base.GetInfo() + " Вид транспорту" + TransportType;
    }
}


class Proizdnuy : TransportTicket
{
    private int Days;
    public Proizdnuy(string code, string name, int price, int days) : base(code, name, price)
    {
        Days = days;
    }

    public override string GetInfo()
    {
        return base.GetInfo() + "Кількість днів" + Days;
    }
}

class Program
{ 
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        List<TransportTicket> list = new List<TransportTicket>();

        list.Add(new SingleRide("001", "Метро", 10, "метро"));
        list.Add(new SingleRide("002", "Трамвай", 8, "трамвай"));
        list.Add(new Proizdnuy("M01", "Проїзний на місяць", 400, 30));
        list.Add(new Proizdnuy("Y01", "Проїзний на рік", 6000, 365));


        int totalSum = 0;
        int expensiveCount = 0;

        foreach (var bilet in list)
        {
            Console.WriteLine(bilet.GetInfo());
            totalSum = totalSum + bilet.GetPrice();
            if (bilet.IsExpensive())
            {
                expensiveCount++;
            }
        }
        Console.WriteLine($"Загальна кількість  квитків: {TransportTicket.Count}");
        Console.WriteLine($"Загальна сума: {totalSum} грн");
        Console.WriteLine($"Кількість дорогих квитків: {expensiveCount}");
    }
}
