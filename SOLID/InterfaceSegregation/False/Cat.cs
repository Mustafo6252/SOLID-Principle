namespace SOLID.InterfaceSegregation.False;

public class Cat:IAnimal
{
    public void Fly()
    {
        throw new KeyNotFoundException();
    }

    public void Walk()
    {
        Console.WriteLine("Cat Walk");
    }

    public void Eat()
    {
        Console.WriteLine("Cat Eat");
    }
}