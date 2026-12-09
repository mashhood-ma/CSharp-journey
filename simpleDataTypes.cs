namespace simpleDataTypes
{
    class Program
    {
        static void Main(string[] arg)
        {
            Console.WriteLine("enter the first number:");
            string num1 = Console.ReadLine();

            Console.WriteLine("enter the second number:");
            string num2 = Console.ReadLine();

            int Num1 = Convert.ToInt32(num1);
            int Num2 = Convert.ToInt32(num2);

            int result = Num1 + Num2;

            Console.WriteLine("sum of ur numbers is: " + result);

            // Console.ReadKey(); // if i comment this line, the app automatically closes when the stuff is over.
        }
    }
}