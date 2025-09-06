namespace SOLID.DependencyInvertion.False;

public class PetrolEngine
{
    public void Start()
    {
        Console.WriteLine("Petrol engine  started");
    }

    public void Accelerate()
    {
        Console.WriteLine("PetrolEngine accelerated");
    }

    public void Stop()
    {
        Console.WriteLine("PetrolEngine stopped");
    }
}