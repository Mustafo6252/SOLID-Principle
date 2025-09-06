namespace SOLID.InterfaceSegregation.False;

public class Bird:IAnimal
{
    public void Fly()
    {
        Console.WriteLine("Bird fly");
    }

    public void Walk()
    {
        Console.WriteLine("Bird walk");
    }

    public void Eat()
    {
        Console.WriteLine("Bird eat");
    }
}