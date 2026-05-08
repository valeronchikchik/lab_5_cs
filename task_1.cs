using System;

namespace Geometry
{
    class Line
    {
        private double A;
        private double B;
        private double C;
        public Line(double a, double b, double c)
        {
            A = a;
            B = b;
            C = c;
        }
        public void Input()
        {
            Console.Write("Введіть A: ");
            A = Convert.ToDouble(Console.ReadLine());

            Console.Write("Введіть B: ");
            B = Convert.ToDouble(Console.ReadLine());

            Console.Write("Введіть C: ");
            C = Convert.ToDouble(Console.ReadLine());
        }

        public void Output()
        {
            Console.WriteLine($"Рівняння прямої: {A}x + {B}y + {C} = 0");
        }

        public bool IsParallel(Line other)
        {
            return (A * other.B - other.A * B) == 0;
        }

        public void Intersection(Line other)
        {
            double determinant = A * other.B - other.A * B;

            if (determinant == 0)
            {
                Console.WriteLine("Прямі паралельні або співпадають.");
                return;
            }

            double x = (B * other.C - other.B * C) / determinant;
            double y = (C * other.A - other.C * A) / determinant;

            Console.WriteLine($"Точка перетину: ({x:F2}; {y:F2})");
        }

        public bool ContainsPoint(double x, double y)
        {
            return (A * x + B * y + C) == 0;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("Введення першої прямої:");
            Line line1 = new Line(0, 0, 0);
            line1.Input();

            Console.WriteLine("\nВведення другої прямої:");
            Line line2 = new Line(0, 0, 0);
            line2.Input();

            Console.WriteLine("\nПрямі:");
            line1.Output();
            line2.Output();

            if (line1.IsParallel(line2))
                Console.WriteLine("\nПрямі паралельні.");
            else
                Console.WriteLine("\nПрямі не паралельні.");

            Console.WriteLine();
            line1.Intersection(line2);

            Console.WriteLine("\nПеревірка точки:");
            Console.Write("Введіть x: ");
            double px = Convert.ToDouble(Console.ReadLine());

            Console.Write("Введіть y: ");
            double py = Convert.ToDouble(Console.ReadLine());

            if (line1.ContainsPoint(px, py))
                Console.WriteLine("Точка належить першій прямій.");
            else
                Console.WriteLine("Точка НЕ належить першій прямій.");
        }
    }
}