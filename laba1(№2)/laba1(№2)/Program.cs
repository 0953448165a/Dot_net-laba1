using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

        while (true)
        {
            Console.WriteLine("\n===== МЕНЮ =====");
            Console.WriteLine("1 - Лінійний процес");
            Console.WriteLine("2 - Розгалужений процес");
            Console.WriteLine("3 - Циклічний процес");
            Console.WriteLine("0 - Вихід");
            Console.Write("Ваш вибір: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    LinearProcess();
                    break;
                case "2":
                    BranchProcess();
                    break;
                case "3":
                    CycleProcess();
                    break;
                case "0":
                    Console.WriteLine("Програма завершена.");
                    return;
                default:
                    Console.WriteLine("Невірний вибір!");
                    break;
            }
        }
    }

    // 1️⃣ Лінійний процес
    static void LinearProcess()
    {
        Console.WriteLine("\n--- ЛІНІЙНИЙ ПРОЦЕС ---");
        Console.WriteLine("Умова:");
        Console.WriteLine("Дано радіус r і висоту h циліндра.");
        Console.WriteLine("Обчислити площу поверхні S = 2πr(r+h)");
        Console.WriteLine("та об'єм V = πr²h.");
        Console.WriteLine("Умова: r > 0, h > 0.\n");

        Console.Write("Введіть r: ");
        double r = double.Parse(Console.ReadLine() ?? "0");

        Console.Write("Введіть h: ");
        double h = double.Parse(Console.ReadLine() ?? "0");

        if (r <= 0 || h <= 0)
        {
            Console.WriteLine("Помилка: r > 0 та h > 0.");
            return;
        }

        double S = 2 * Math.PI * r * (r + h);
        double V = Math.PI * r * r * h;

        Console.WriteLine($"S = {S:F4}");
        Console.WriteLine($"V = {V:F4}");
    }

    // 2️⃣ Розгалужений процес
    static void BranchProcess()
    {
        Console.WriteLine("\n--- РОЗГАЛУЖЕНИЙ ПРОЦЕС ---");
        Console.WriteLine("Умова:");
        Console.WriteLine("Дано число x.");
        Console.WriteLine("Якщо x ≥ 0, то y = √x + 2x.");
        Console.WriteLine("Якщо x < 0, то y = x² − 3x.\n");

        Console.Write("Введіть x: ");
        double x = double.Parse(Console.ReadLine() ?? "0");

        double y;

        if (x >= 0)
            y = Math.Sqrt(x) + 2 * x;
        else
            y = x * x - 3 * x;

        Console.WriteLine($"y = {y:F4}");
    }

    // 3️⃣ Циклічний процес
    static void CycleProcess()
    {
        Console.WriteLine("\n--- ЦИКЛІЧНИЙ ПРОЦЕС ---");
        Console.WriteLine("Умова:");
        Console.WriteLine("Дано натуральне число n.");
        Console.WriteLine("Обчислити суму S = 1/1² + 1/2² + ... + 1/n².");
        Console.WriteLine("Умова: n > 0.\n");

        Console.Write("Введіть n: ");
        int n = int.Parse(Console.ReadLine() ?? "0");

        if (n <= 0)
        {
            Console.WriteLine("Помилка: n має бути > 0.");
            return;
        }

        double S = 0;

        for (int i = 1; i <= n; i++)
        {
            S += 1.0 / (i * i);
        }

        Console.WriteLine($"S = {S:F6}");
    }
}