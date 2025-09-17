using System;

namespace NumericalMethods
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Параметры
            double a = 0.0;
            double b = 2.0;
            double h = 0.2;
            double epsilon = 1e-6;
            double sqrtPi = Math.Sqrt(Math.PI);

            Console.WriteLine("Табулирование функции ошибок erf(x)");
            Console.WriteLine("на отрезке [0, 2] с шагом 0.2");
            Console.WriteLine("с точностью ε = 10^-6");
            Console.WriteLine();
            Console.WriteLine("   x       erf(x)");
            Console.WriteLine("---------------------");

            // Табулирование
            for (double x = a; x <= b + h / 2; x += h)
            {
                double erfValue = CalculateErfOptimized(x, epsilon, sqrtPi);
                Console.WriteLine($"{x,5:F1}   {erfValue,9:F6}");
            }

        }
        static double CalculateErfOptimized(double x, double epsilon, double sqrtPi)
        {
            if (x == 0.0)
                return 0.0;

            double sum = 0.0;
            double term = x; // первый член при n=0
            int n = 0;

            do
            {
                sum += term;
                n++;

                // Рекуррентное вычисление следующего члена
                // a_{n} = a_{n-1} * (-x²) * (2n-1) / (n * (2n+1))
                term = term * (-x * x) * (2 * n - 1) / (n * (2 * n + 1));

            } while (Math.Abs(term) >= epsilon);

            return (2.0 / sqrtPi) * sum;
        }

    }
}
