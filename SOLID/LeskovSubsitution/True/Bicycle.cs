namespace SOLID.LeskovSubsitution.True;

public class Bicycle:IVehicle
{
    public void GoForward()
    {
        Console.WriteLine("Bicycle go forward");
    }

    public void GoBack()
    {
       Console.WriteLine("Bicycle go back");
    }
}