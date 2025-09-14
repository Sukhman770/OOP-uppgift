

namespace OOP_uppgift
{
    // Main class 
   public class Car
        { 

        // attributes 
        public string brand;
        public string model;
        public int year;

        //methods
        public void Start()
        {
            Console.WriteLine("The car is starting");
        }
        public void Stop()
        {
            Console.WriteLine("The car is stopping");
        }
    }

    // subclass of Car
    public class motorcycle : Car
    {
        // attributes + inherited attributes from Car class
        public int wheels;

        // methods + inherited methods from Car class
        public new void Start()
        {
            Console.WriteLine("The motorcycle is not starting");
        }


    }


}
