namespace SOLID.DependencyInvertion.True;

public class ElectrEngine:IEngine
{
    public void Start()
    {
        Console.WriteLine("Electr car started");
    }

    public void Accelerate()
    {
        Console.WriteLine("Electr car accelerate");
    }

    public void Stop()
    {
        Console.WriteLine("Electr car stopped");
    }
}