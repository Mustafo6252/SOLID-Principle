namespace SOLID.LeskovSubsitution.False;

public class Car:IVehicle
{
    public void StartEngine()
    {
        Console.WriteLine("Car start engine");
    }

    public void StopEngine()
    {
        Console.WriteLine("Car stop engine");
    }

    public void GoForward()
    {
        Console.WriteLine("Car go forward");
    }

    public void GoBack()
    {
        Console.WriteLine("Car go back");
    }
}