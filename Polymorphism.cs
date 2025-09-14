

namespace OOP_uppgift
{

    // Main class of the tree
    public class Human
    {
       public string Name;

        public string weight;

        public virtual void Speak()
        {
            Console.WriteLine("Hey there");
        }




    }

    public class Swede : Human
    {
        public override void Speak()
        {
            Console.WriteLine("Hej där");
        }
    }


    public class spanish : Human
    {
        public override void Speak()
        {
            Console.WriteLine("Hola");
        }
    }
}
