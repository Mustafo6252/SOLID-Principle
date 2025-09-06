

namespace SOLID.DependencyInvertion.True
{
    public class Car
    {
        private readonly IEngine engine;
        public Car(IEngine engine)
        {
            this.engine = engine;
        }

        public void Drive()
        {
            engine.Start();
            engine.Accelerate();
            engine.Stop();
        }
    
    }
}