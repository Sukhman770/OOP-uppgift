
namespace OOP_uppgift
{
    public class User
    {
        // protected from the rest of the app 
        // but accessible from methods that are public
        private string username;

        // constructor - We have to spefify the object when we create it for classes 
         public User(string username)
        { 

            username = username;
        }


        // created a public method so that i can access the private attribute

        public string Name
        {
            get { return username; }
            set { username = value; }
        }

    }


}
