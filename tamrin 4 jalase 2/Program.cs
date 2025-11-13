// tamrin 4 jalase 2
using System;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("Aval x vared kon bad space bad y");

            Console.WriteLine("Enter p1 (x y):");
            var p1 = ReadPoint();

            Console.WriteLine("Enter p2 (x y):");
            var p2 = ReadPoint();

            Console.WriteLine("Enter p3 (x y):");
            var p3 = ReadPoint();

            bool onLine =
                (p2.y - p1.y) * (p3.x - p1.x) ==
                (p3.y - p1.y) * (p2.x - p1.x);

            Console.WriteLine(onLine
                ? "P3 is on line"
                : "P3 is not on line");

            Console.WriteLine("\nPress Enter to continue or type 'exit' to quit.");
            if (Console.ReadLine().ToLower() == "exit")
                break;
        }
    }

    static (double x, double y) ReadPoint()
    {
        var parts = Console.ReadLine().Split();
        return (double.Parse(parts[0]), double.Parse(parts[1]));
    }
}
