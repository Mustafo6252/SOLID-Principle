using SOLID.DependencyInvertion.False;

Car car = new Car();
car.Drive();


namespace SOLID.DependencyInvertion.False
{
    public class Car
    {
        private readonly PetrolEngine engine;
        public Car()
        {
            this.engine = new PetrolEngine();
        }

        public void Drive()
        {
            engine.Start();
            engine.Accelerate();
            engine.Stop();
        }
    }
}
