namespace SOLID.InterfaceSegregation.True;

public class Bird: IEatingAnimal, IFlyingAnimal,IWalkingAnimal
{
    public void Eat()
    {
        Console.WriteLine("Bird Eat");
    }

    public void Fly()
    {
        Console.WriteLine("Bird Fly");
    }

    public void Walk()
    {
       Console.WriteLine("Bird Walk");
    }
}