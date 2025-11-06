namespace AvtoMMC;
public class CarDatabase
{
    public List<Car> Cars = new List<Car>();

    public bool Alis(Car car, BankService bank)
    {
        if (bank.Balance < car.Price)
        {
            Console.WriteLine("Bank hesabınızda yeterincə vesait yoxdur!");
            Console.WriteLine($"Hal-hazırkı balans: {bank.Balance}$, Masının qiyməti: {car.Price}$");
            return false;
        }

        bank.Balance -= car.Price;
        Cars.Add(car);

        Console.WriteLine("Masın avtosalonuna getirildi.");

        return true;
    }

    public void Satis(int id, BankService bank)
    {
        var car = Cars.FirstOrDefault(x => x.Id == id);

        if (car == null)
        {
            Console.WriteLine("Maşın tapılmadı.");
            return;
        }

        bank.Balance += car.Price;
        Cars.Remove(car);

        Console.WriteLine("Maşın satıldı! Pul bank hesabına əlavə olundu.");
    }

    public void ShowAllCars()
    {
        if (Cars.Count == 0)
        {
            Console.WriteLine("Avtosalonda maşın yoxdur.");
            return;
        }

        foreach (var c in Cars)
            Console.WriteLine(c);
    }

    public void RentCar(int id)
    {
        var car = Cars.FirstOrDefault(x => x.Id == id);

        if (car == null)
        {
            Console.WriteLine("Maşın tapılmadı!");
            return;
        }

        if (car.IsAvailable==false)
        {
            Console.WriteLine("Maşın artıq rentdədir!");
            return;
        }

        car.IsAvailable = false;
        Console.WriteLine("Maşın rentə verildi!");
    }

    public void ReturnRent(int id)
    {
        var car = Cars.FirstOrDefault(x => x.Id == id);

        if (car == null)
        {
            Console.WriteLine("Maşın tapılmadı!");
            return;
        }

        if (car.IsAvailable==true)
        {
            Console.WriteLine("Bu maşın artıq avtosalondadır!");
            return;
        }

        car.IsAvailable = true;
        Console.WriteLine("Maşın rentdən qaytarıldı!");
    }
}