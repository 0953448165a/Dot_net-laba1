using System;
using System.Globalization;

class Program
{
    static double Cbrt(double v)
    {
        return v >= 0 ? Math.Pow(v, 1.0 / 3.0) : -Math.Pow(-v, 1.0 / 3.0);
    }

    static void Main()
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

        Console.WriteLine("y = cbrt(cos(ax)) + k*cos(ax)/ln(ax)\n");

        Console.Write("Введіть a: ");
        double a = double.Parse(Console.ReadLine() ?? "0");

        Console.Write("Введіть k: ");
        double k = double.Parse(Console.ReadLine() ?? "0");

        Console.Write("Введіть xmin: ");
        double xmin = double.Parse(Console.ReadLine() ?? "0");

        Console.Write("Введіть xmax: ");
        double xmax = double.Parse(Console.ReadLine() ?? "0");

        Console.Write("Введіть dx: ");
        double dx = double.Parse(Console.ReadLine() ?? "0");

        if (dx <= 0 || xmin > xmax)
        {
            Console.WriteLine("Помилка: dx > 0 та xmin ≤ xmax.");
            return;
        }

        Console.WriteLine("\n   x\t\t y");
        Console.WriteLine("----------------------------------------");

        for (double x = xmin; x <= xmax; x += dx)
        {
            double ax = a * x;

            if (ax <= 0)
            {
                Console.WriteLine($"{x:F4}\t невизначено (ax ≤ 0)");
                continue;
            }

            double ln = Math.Log(ax);

            if (Math.Abs(ln) < 1e-12)
            {
                Console.WriteLine($"{x:F4}\t невизначено (ln(ax)=0)");
                continue;
            }

            double y = Cbrt(Math.Cos(ax)) + (k * Math.Cos(ax)) / ln;

            Console.WriteLine($"{x:F4}\t {y:F6}");
        }
    }
}