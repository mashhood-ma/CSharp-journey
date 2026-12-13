

using FirstCSharp;

namespace simpleDataTypes
{
    class Program
    {
        static void Main(string[] arg)
        {
            // Console.WriteLine("enter the first number:");
            // string num1 = Console.ReadLine();

            // Console.WriteLine("enter the second number:");
            // string num2 = Console.ReadLine();

            // int Num1 = Convert.ToInt32(num1);
            // int Num2 = Convert.ToInt32(num2);

            // int result = Num1 + Num2;

            // Console.WriteLine("sum of ur numbers is: " + result);


            // User User1 = new User("mashhood", "mahmoodi", "1213", "fhsdkfh");
            // User1.name = "mashhood";
            // User1.lastName = "mahmoodi";
            // User1.phonenumebr = "1223";
            // User1.email = "mashhood1288@gmail.com";

            // Console.WriteLine(User1.name + " " + User1.lastName);
            // Console.ReadKey(); // if i comment this line, the app automatically closes when the stuff is over.

            // Console.WriteLine("how many people do u need?");
            // int number = Convert.ToInt32(Console.ReadLine());
            // User[] people = new User[number];

            // for (int i = 0; i < number; i++)
            // {
            //     Console.WriteLine($"enter user {i+1} name");
            //     string name =  Convert.ToString(Console.ReadLine());

            //     Console.WriteLine($"enter user {i+1} lastname");
            //     string lastname =  Convert.ToString(Console.ReadLine());

            //     Console.WriteLine($"enter user {i+1} phonenumber");
            //     string phonenumber =  Convert.ToString(Console.ReadLine());

            //     Console.WriteLine($"enter user {i+1} email");
            //     string email =  Convert.ToString(Console.ReadLine());

            //     User p = new User(name, lastname, phonenumber, email);

            //     people[i] = p;
            // }

            // foreach(User user in people)
            // {
            //     Console.WriteLine($"name:{user.name}");
            // }

            // Statics statics = new Statics();
            // statics.name = "mashhood";
            // Statics.website = "yuhahah";


            // Statics m1 = new Statics();
            // Statics m2 = new Statics();
            // Statics m3 = new Statics();
            // Statics m4 = new Statics();
            // Statics m5 = new Statics();

            // Console.ReadKey();


            Parent parent1 = new Parent();
            parent1.minus(1,3);

            Child child1 = new Child();
            child1.multiple(12, 4); // method of itself
            child1.sum(3,5); // parent method
        }
    }
}