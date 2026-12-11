// using System.Drawing;

// namespace exeptions
// {
//     class Program2
//     {
//         static void Main(string[] arg)
//         {
//             int num1 = 0;
//             int num2 = 0;

//             try
//             {
//                 Console.WriteLine("yo bro gimme ur first number:");
//                 num1 = Convert.ToInt32(Console.ReadLine());
//                 Console.WriteLine("gimme ur second number:");
//                 num2 = Convert.ToInt32(Console.ReadLine());
//             }
//             catch
//             {
//                 Console.ForegroundColor = ConsoleColor.Red;
//                 Console.WriteLine("Error!");
//                 Console.ResetColor();
//             }finally
//             {
//                 Console.Clear();
//             }

//             int result = num1 + num2;
//             Console.WriteLine(result);
//         }
//     }
// }