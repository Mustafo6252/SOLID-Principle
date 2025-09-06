namespace SOLID.Open_Closed.True;

public class MakingChicken: IMakingFood
{
    public void MakeFood()
    {
        Console.WriteLine("Tovuq sotib olinadi");
        Console.WriteLine("Suvda qaynatiladi");
        Console.WriteLine("Ziravor qo'shiladi");
        Console.WriteLine("Ovqat tayyor");
    }
}