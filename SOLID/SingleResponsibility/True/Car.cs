namespace SOLID.SingleResponsibility;

public class newCar
{
    public string Brand { get; set; }
    public string Model { get; set; }
    public decimal Price { get; set; }
    public string Color { get; set; }

    public newCar(string brand, string model, decimal price, string color)
    {
        Brand = brand;
        Model = model;
        Price = price;
        Color = color;
    }
}