Console.Write("Введите координату x1: ");
double x1 = double.Parse(Console.ReadLine()!);
Console.Write("Введите координату y1: ");
double y1 = double.Parse(Console.ReadLine()!);
Console.Write("Введите координату x2: ");
double x2 = double.Parse(Console.ReadLine()!);
Console.Write("Введите координату y2: ");
double y2 = double.Parse(Console.ReadLine()!);

Rectangle rect = new Rectangle(x1, y1, x2, y2);
rect.Print();

class Rectangle
{
    private double _x1 = 0;
    public double X1
    {
        get { return _x1; }
        set { _x1 = value; }
    }

    private double _y1 = 0;
    public double Y1
    {
        get { return _y1; }
        set { _y1 = value; }
    }

    private double _x2 = 0;
    public double X2
    {
        get { return _x2; }
        set { _x2 = value; }
    }

    private double _y2 = 0;
    public double Y2
    {
        get { return _y2; }
        set { _y2 = value; }
    }

    public Rectangle(double _x1, double _y1, double _x2, double _y2)
    {
        X1 = _x1;
        Y1 = _y1;
        X2 = _x2;
        Y2 = _y2;
    }

    public double Distance()
    {
        return Math.Sqrt(Math.Pow(_x2 - _x1, 2) + Math.Pow(_y2 - _y1, 2));
    }

    public void Print()
    {
        Console.WriteLine($"Первая точка ({X1}, {Y1}), вторая точка ({X2}, {Y2}), расстояние между ними {Distance()}");
    }
}