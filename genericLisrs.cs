namespace FirstCSharp;

class Program
{
    static void Main(string[] arg)
    {
        List<int> nums = new List<int>();

        nums.Add(5); //adds to the list
        nums.Add(23);
        nums.Add(12);
        nums.Remove(5); // removes the given value
        nums.RemoveAt(1); //remoes the given index


        List<string> names = new List<string>();

        names.Add("mashhood");
        names.Add("mammad");


        foreach (string name in names)
        {
            Console.WriteLine(name);
        }
    }
}