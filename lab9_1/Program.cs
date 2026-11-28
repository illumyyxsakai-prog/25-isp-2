Console.Write("Введите координату по горизонтали:");
double x = double.Parse(Console.ReadLine()!);
Console.Write("Введите координату по вертикали:");
double y = double.Parse(Console.ReadLine()!);
Rectangle rect = new Rectangle(x, y);
rect.Print();
class Rectangle
{
    private double x1;
    public double X1
    {
        private get { return x1; }
        set { x1 = value; }
    }
    private double y1;
    public double Y1
    {
        private get { return y1; }
        set { y1 = value; }
    }
    public Rectangle(double _x, double _y)
    {
        X1 = _x;
        Y1 = _y;
    }
    private double Area()
    {
        return Math.Abs(x1) * Math.Abs(y1);
    }
    public void Print()
    {
        Console.WriteLine($"Прямоугольник с точками ({x1}, {y1}) и осями его площадь {Area()}");
    }
}