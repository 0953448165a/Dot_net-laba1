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
        Console.WriteLine("Завдання №1: y = cbrt( c*x - a + ln(x) / (2*sin(pi/3 + x)) )\n");
        Console.Write("Введіть x: ");
        double x = double.Parse(Console.ReadLine() ?? "0");
        Console.Write("Введіть a: ");
        double a = double.Parse(Console.ReadLine() ?? "0");
        Console.Write("Введіть c: ");
        double c = double.Parse(Console.ReadLine() ?? "0");
        double denom = 2.0 * Math.Sin(Math.PI / 3.0 + x);

        if (x <= 0 || Math.Abs(denom) < 1e-12)
        {
            Console.WriteLine("\nФункція не визначена при даному x.");
            Console.WriteLine("Умови: x > 0 і sin(pi/3 + x) ≠ 0.");
            return;
        }
        double inside = c * x - a + Math.Log(x) / denom;
        double y = Cbrt(inside);

        Console.WriteLine($"\nРезультат: y = {y}");
    }
}