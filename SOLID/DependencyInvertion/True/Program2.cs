using SOLID.DependencyInvertion.True;

namespace SOLID;
public class Program2
{
    public static void Main(string[] args)
    {
        var car = new Car(new PetrolEngine());
        car.Drive();

        var car2 = new Car(new ElectrEngine());
        car2.Drive();
    }
}
