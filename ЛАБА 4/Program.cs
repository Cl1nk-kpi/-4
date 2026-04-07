using System.ComponentModel.Design;

    public abstract class Clothes
    {
    public string Colour { get; set; }
    public string Name { get; set; }
    public int Size { get; set; }


    public Clothes(string colour, string name, int size)
    {
        Colour = colour;
        Name = name;
        Size = size;
    }

    public abstract void Wear();

    }


    public class JAcket: Clothes
    {
        public string IsWinter { get; set; }

        public JAcket(string colour, string name, int size, string isWinter): base(colour, name , size)
        {
            IsWinter = isWinter;
            
        }

        public override void Wear()
        {
        Console.WriteLine($" вдів куртку {Name} , ЗАстібнув блискавку");
        }

        public void Choose(string season)
        {
            Console.WriteLine($"ВИбираю куртку на сезон : {season}");
        }

        public void Choose(string season, int temperature)
        {
            if (temperature < 0)
            {
                Console.WriteLine($"ВИбираю куртку на сезон : {season} , бо температура: {temperature}   ,Берем теплу курточку");
            }
            else
            {
                Console.WriteLine($"ВИбираю куртку на сезон : {season} , бо температура: {temperature}   ,Берем тонку курточку");
            }

        }


    }

    public class Shirt : Clothes
    {
    
        public string Material { get; set; }

   
        public Shirt(string colour, string name, int size, string material) : base(colour, name, size)
        {
            Material = material;
        }
    
        public override void Wear()
        {
            Console.WriteLine($" вдів сорочку {Name} , ЗАстібнув гудзики");
        }
    
    }



    public class Pants : Clothes
    {

        public string Sport { get; set; }


        public Pants(string colour, string name, int size, string sport) : base(colour, name, size)
        {
            Sport = sport;
        }

        public override void Wear()
        {
            Console.WriteLine($" вдів штани {Name} , ЗАстібнув все шо тільки мона");
        }
        
    }

    public class Sneakers : Clothes
    {

        public string Shnurki { get; set; }


        public Sneakers(string colour, string name, int size, string shnurki) : base(colour, name, size)
        {
             Shnurki = shnurki;
        }

        public override void Wear()
        {
            Console.WriteLine($" вдів кросівки {Name} , зав'язав шнурки");
        }

    }
class Program 
{
    static void ChoseItem(Clothes item)
    {
        Console.WriteLine($"Взяв з шафи: {item.Name} колір: {item.Colour} розмір: {item.Size}");
    }

    static void Main()
    {
        Console.InputEncoding = Console.OutputEncoding = System.Text.Encoding.UTF8;

        JAcket myJacket = new JAcket("Чорний", "Пуховик", 48, "Так, зимова");
        JAcket mynewJacket = new JAcket("Чорний", "Вітровка", 48, "не зимова");
        Shirt myShirt = new Shirt("Білий", "Офісна сорочка", 42, "Бавовна");
        Pants myPants = new Pants("Чорний", "Джинси", 48, "Спортік");
        Sneakers mySneakers = new Sneakers("Чорний", "Adidas", 48, "Шнурки");
        myJacket.Wear();
        myShirt.Wear();
        myJacket.Choose("Зима");
        myJacket.Choose("Зима", -10);
        Console.WriteLine("\n");
        myJacket.Choose("Весна");
        myJacket.Choose("Весна", 10);
        mySneakers.Wear();
        myPants.Wear();

        Console.WriteLine("ВДІВАЄМСЯ");
        Console.WriteLine("\n");
        ChoseItem(myShirt);
        ChoseItem(myShirt);
        ChoseItem(mySneakers);
        ChoseItem(myJacket);
    }
}
