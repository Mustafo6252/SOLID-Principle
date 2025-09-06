namespace SOLID.SingleResponsibility;

public class About
{
    private newCar Cobalt = new newCar("Chevrolet", "4", 120_000_000, "Oq");

    public void Information()
    {
        Console.WriteLine($"Brand: {Cobalt.Brand}," +
                          $" Model: {Cobalt.Model}," +
                          $" Price: {Cobalt.Price}, " +
                          $"Color: {Cobalt.Color}");
    }
}