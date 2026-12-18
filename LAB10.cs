using System;

class Program
{
    static double F(double x)
    {
        return x / Math.Sqrt(1.0 + 2.0 * Math.Pow(x, 3));
    }

    static double LeftRectangles(double a, double b, int n)
    {
        double h = (b - a) / n;
        double sum = 0.0;
        for (int i = 0; i < n; i++)
        {
            sum += F(a + i * h);
        }
        return h * sum;
    }

    static double RightRectangles(double a, double b, int n)
    {
        double h = (b - a) / n;
        double sum = 0.0;
        for (int i = 1; i <= n; i++)
        {
            sum += F(a + i * h);
        }
        return h * sum;
    }

    static double MidRectangles(double a, double b, int n)
    {
        double h = (b - a) / n;
        double sum = 0.0;
        for (int i = 0; i < n; i++)
        {
            sum += F(a + (i + 0.5) * h);
        }
        return h * sum;
    }

    static double Trapezoidal(double a, double b, int n)
    {
        double h = (b - a) / n;
        double sum = (F(a) + F(b)) / 2.0;
        for (int i = 1; i < n; i++)
        {
            sum += F(a + i * h);
        }
        return h * sum;
    }

    static double Simpson(double a, double b, int n)
    {
        double h = (b - a) / n;
        double oddSum = 0.0;
        double evenSum = 0.0;
        for (int i = 1; i < n; i += 2)
        {
            oddSum += F(a + i * h);
        }
        for (int i = 2; i < n; i += 2)
        {
            evenSum += F(a + i * h);
        }
        return (h / 3.0) * (F(a) + F(b) + 4.0 * oddSum + 2.0 * evenSum);
    }

    static void Main()
    {
        double a = 0.0;
        double b = 1.0;
        int n = 100;

        double left = LeftRectangles(a, b, n);
        double right = RightRectangles(a, b, n);
        double mid = MidRectangles(a, b, n);
        double trap = Trapezoidal(a, b, n);
        double simp = Simpson(a, b, n);

        string line = "+----------------------------+----------------+";
        Console.WriteLine("Вариант 6, n = 100, h = 0.01");
        Console.WriteLine(line);
        Console.WriteLine("| {0,-26} | {1,14} |", "Метод", "Значение I");
        Console.WriteLine(line);
        Console.WriteLine("| {0,-26} | {1,14:F8} |", "Левых прямоугольников", left);
        Console.WriteLine("| {0,-26} | {1,14:F8} |", "Правых прямоугольников", right);
        Console.WriteLine("| {0,-26} | {1,14:F8} |", "Средних прямоугольников", mid);
        Console.WriteLine("| {0,-26} | {1,14:F8} |", "Метод трапеций", trap);
        Console.WriteLine("| {0,-26} | {1,14:F8} |", "Метод парабол (Симпсона)", simp);
        Console.WriteLine(line);
    }
}
