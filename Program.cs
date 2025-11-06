using AvtoMMC;
using System;

class Program
{
    static void Main()
    {
        CarDatabase db = new CarDatabase();
        BankService bank = new BankService();

        const int adminCode = 1234;

        while (true)
        {
            Console.WriteLine("AvtoMMC-de xos gorduk sizi ,Buyurun.");
        Eveel:
            Console.WriteLine("1. Admin");
            Console.WriteLine("2. Alıcı");
            Console.WriteLine("3. Cıxıs");

            Console.Write("Seçiminizi edin: ");
            int secim = int.Parse(Console.ReadLine());

            switch (secim)
            {
                case 1:
                    AdminMenu(db, bank, adminCode);
                    break;

                case 2:
                    AliciMenu(db, bank);
                    break;

                case 3:
                    return;

                default:
                    Console.WriteLine("Yanlıs secim!");
                    goto Eveel;
            }
        }
    }

    static void AdminMenu(CarDatabase db, BankService bank, int adminCode)
    {
        Console.Write("Admin kodu daxil edin: ");
        int code = int.Parse(Console.ReadLine());

        if (code != adminCode)
        {
            Console.WriteLine("Səhv kod!");
            return;
        }

        while (true)
        {
            Console.WriteLine("---------------------------------------------------");
            Console.WriteLine("Buyurun Muellim, ne qulluq.");
        Evvel:
            Console.WriteLine("1. Masınlarım");
            Console.WriteLine("2. Bank Hesabım");
            Console.WriteLine("3. Masın elave etmek");
            Console.WriteLine("4. Geri");

            Console.Write("Secim: ");
            int secim = int.Parse(Console.ReadLine());

            switch (secim)
            {
                case 1:
                    db.ShowAllCars();
                    goto Evvel;

                case 2:
                    bank.ShowBalance();
                    break;

                case 3:
                    AddCarToSalon(db, bank);
                    goto Evvel;


                case 4:
                    return;
            }
        }
    }

    static void AddCarToSalon(CarDatabase db, BankService bank)
    {
        Console.Write("Id: ");
        int id = int.Parse(Console.ReadLine());

        Console.Write("Brand: ");
        string brand = Console.ReadLine();

        Console.Write("Model: ");
        string model = Console.ReadLine();

        Console.Write("Price: ");
        int price = int.Parse(Console.ReadLine());

        Console.Write("Year: ");
        int year = int.Parse(Console.ReadLine());

        db.Alis(new Car(id, brand, model, price, year), bank);
    }

    static void AliciMenu(CarDatabase db, BankService bank)
    {
        while (true)
        {
            Console.WriteLine("MAŞINLAR");
            db.ShowAllCars();

            Console.WriteLine("\n1. Rent");
            Console.WriteLine("2. Satın almaq");
            Console.WriteLine("3. İl uzre filtr");
            Console.WriteLine("4. Geri");

            Console.Write("Seciminiz: ");
            int secim = int.Parse(Console.ReadLine());

            switch (secim)
            {
                case 1:
                    Console.Write("Rent ucun masınin Id: ");
                    db.RentCar(int.Parse(Console.ReadLine()));
                    break;

                case 2:
                    Console.Write("Alınacaq masınnin Id: ");
                    db.Satis(int.Parse(Console.ReadLine()), bank);
                    break;

                case 3:
                    FilterByYear(db);
                    break;

                case 4:
                    return;
            }
        }
    }


    static void FilterByYear(CarDatabase db)
    {
        Console.Write("Minimum il: ");
        int min = int.Parse(Console.ReadLine());

        Console.Write("Maksimum il: ");
        int max = int.Parse(Console.ReadLine());

        Console.WriteLine($"{min} - {max} arası masınlar");

        var filtered = db.Cars.Where(x => x.Year >= min && x.Year <= max).ToList();

        if (filtered.Count == 0)
        {
            Console.WriteLine("Bu aralıqda masın yoxdur.");
            return;
        }

        foreach (var car in filtered)
            Console.WriteLine(car);
    }
}