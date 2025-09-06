namespace SOLID.DependencyInvertion.True;

public class PetrolEngine:IEngine
{
    public void Start()
    {
        Console.WriteLine("Petrol Car Start");
    }

    public void Accelerate()
    {
       Console.WriteLine("Petrol Car Accelerate");
    }

    public void Stop()
    {
        Console.WriteLine("Petrol Car Stop");
    }
}