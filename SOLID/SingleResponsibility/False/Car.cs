namespace SOLID.SingleResponsibility;

public class Car
{
    public string Brand { get; set; }
    public string Model { get; set; }
    public decimal Price { get; set; }
    public string Color { get; set; }

    public Car(string brand, string model, decimal price, string color)
    {
        Brand = brand;
        Model = model;
        Price = price;
        Color = color;
    }

    public void Information()
    {
        Console.WriteLine($"Brand: {Brand}, Model: {Model}, Price: {Price}, Color: {Color}");
    }
}