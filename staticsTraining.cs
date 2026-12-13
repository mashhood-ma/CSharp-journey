namespace FirstCSharp;

class Statics
{
    public string name;
    public string family;
    public static string  website;

    public Statics()
    {
        Console.WriteLine("public constructor");
    }

    static Statics()
    {
        Console.WriteLine("static constructor");
    }


}