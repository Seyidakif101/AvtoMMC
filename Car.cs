namespace AvtoMMC;
public class Car
{
    public int Id { get; set; }
    public string Brand { get; set; }
    public string Model { get; set; }
    public int Price { get; set; }
    public int Year { get; set; }
    public bool IsAvailable { get; set; } = true;

    public Car(int id, string brand, string model, int price, int year)
    {
        Id = id;
        Brand = brand;
        Model = model;
        Price = price;
        Year = year;
    }

    public override string ToString()
    {
        string status = IsAvailable ? "Avtosalonda (true)" : "Rentdədir (false)";
        return $"{Id} | {Brand} {Model} | {Price}$ | {Year} | Status: {status}";
    }
}
