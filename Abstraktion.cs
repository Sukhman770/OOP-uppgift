
namespace OOP_uppgift
{
    // Abstract class
    public abstract class CreditCard
    {
        public abstract void cardType();


    }

    // subclass of creditCard
    public class  Visa : CreditCard
    {
        public override void cardType()
        {
            Console.WriteLine("This is a Visa card");
        }
    }
    
        
    
    
        
    


}
