namespace FirstCSharp;

class Property
{
    private int _speed;

    public int Speed
    {
        get
        {
            return _speed;
        }
        set
        {
            if (value > 120)
            {
                Console.WriteLine("yo come on slow down");
                _speed = 0;
            }
        }
    }
}