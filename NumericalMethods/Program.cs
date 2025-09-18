using System;

namespace NumericalMethods
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            double a = 0.0;
            double b = 2.0;
            double n = 5;
            double h = (b-a)/n;
            double epsilon = 1e-6;
            double sqrtPi = Math.Sqrt(Math.PI);


            Console.WriteLine();
            Console.WriteLine("   x       erf(x)");
            Console.WriteLine("---------------------");

           
            for (double x = a; x <= b + h / 2; x += h)
            {
                double erfValue = CalculateErfOptimized(x, epsilon, sqrtPi);
                Console.WriteLine($"x={x:F2}, f(x)= {erfValue,9:F6}");
            }

        }
        static double CalculateErfOptimized(double x, double epsilon, double sqrtPi)
        {
            if (x == 0.0)
                return 0.0;

            double sum = 0.0;
            double term = x; 
            int n = 0;

            do
            {
                sum += term;
                n++;

                term = term * (-x * x) * (2 * n - 1) / (n * (2 * n + 1));

            } while (Math.Abs(term) >= epsilon);

            return (2.0 / sqrtPi) * sum;
        }

    }
}
