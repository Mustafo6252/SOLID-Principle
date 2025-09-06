namespace SOLID.LeskovSubsitution.False;

public class Bicycle:IVehicle
{
    public void StartEngine()
    {
        throw new KeyNotFoundException();
    }

    public void StopEngine()
    {
        throw new KeyNotFoundException();
    }

    public void GoForward()
    {
        Console.WriteLine("Bicycle go forward");
    }

    public void GoBack()
    {
        Console.WriteLine("Bicycle go back");
    }
}