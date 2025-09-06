namespace SOLID.InterfaceSegregation.True;

public class Cat: IEatingAnimal,IWalkingAnimal
{
    public void Eat()
    {
        Console.WriteLine("Cat Eat");
    }

    public void Walk()
    {
        Console.WriteLine("Cat Walk");
    }
}