using System;
using System.Globalization;

class Program
{
    // Кубічний корінь
    static double Cbrt(double v)
    {
        return v >= 0 ? Math.Pow(v, 1.0 / 3.0) : -Math.Pow(-v, 1.0 / 3.0);
    }

    static void Main()
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

        Console.WriteLine("y = cbrt(e^2 * x^2 + 2) + ln(x^2 + 1) / (2π)\n");

        Console.Write("Введіть xmin: ");
        double xmin = double.Parse(Console.ReadLine() ?? "0");

        Console.Write("Введіть xmax: ");
        double xmax = double.Parse(Console.ReadLine() ?? "0");

        Console.Write("Введіть dx: ");
        double dx = double.Parse(Console.ReadLine() ?? "0");
        if (dx <= 0 || xmin > xmax)
        {
            Console.WriteLine("Помилка введення даних!");
            Console.WriteLine("Умови: dx > 0 та xmin ≤ xmax.");
            return;
        }

        Console.WriteLine("\n   x\t\t y");
        Console.WriteLine("----------------------------------");

        for (double x = xmin; x <= xmax; x += dx)
        {

            double y = Cbrt(Math.Exp(2) * x * x + 2)
                       + Math.Log(x * x + 1) / (2 * Math.PI);

            Console.WriteLine($"{x:F4}\t {y:F6}");
        }
    }
}