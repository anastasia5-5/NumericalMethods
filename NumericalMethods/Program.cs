using System;
using System.Collections.Generic;

namespace NumericalMethods
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            double a = 0.0;
            double b = 2.0;
            double n = 5;
            double m = 10;
            double h = (b-a)/n;
            double h_1 = (b - a) / m;
            double epsilon = 1e-6;
            double sqrtPi = Math.Sqrt(Math.PI);

            
            Console.WriteLine();
            Console.WriteLine("   x       erf(x)");
            Console.WriteLine("---------------------");

            Console.WriteLine("Задание 1");
            for (int i = 0;i <= n; i++)
            {
                double x = a + i * h;
                double erfValue = CalculateErfOptimized(x, epsilon, sqrtPi);
                Console.WriteLine($"x={x:F1}, f(x)= {erfValue,9:F6}");
            }

            List<double> xNodes = new List<double>();
            List<double> yNodes = new List<double>();
            for(int i = 0; i <= n; i++)
            {
                double x = a + i * h;
                double y = CalculateErfOptimized(x, epsilon, sqrtPi);
                xNodes.Add(x);
                yNodes.Add(y);
            }



            Console.WriteLine("Задание 2");
            Console.WriteLine($"x_1\t\tf(x_1)\t\t\tLn(x_1)\t\t\terr=|f(x_1)-Ln(x_1)|");

            double maxError = 0;
            double maxErrorX = 0;

            for ( int i = 0; i <= m;i++)
            {
                double x_1 = a + i * h_1;
                double erfValue1 = CalculateErfOptimized(x_1, epsilon, sqrtPi);
                double interpolatedValue = LagrangeInterpolation( x_1, xNodes, yNodes );
                double error = Math.Abs(erfValue1 - interpolatedValue);

                if(error > maxErrorX )
                {
                    maxError = error;
                    maxErrorX = x_1;
                }
                //Console.WriteLine($"x={x_1:F1}, f(x)= {erfValue1,9:F6}");
                Console.WriteLine($"{x_1:F2}\t\t{erfValue1:F6}\t\t{interpolatedValue:F6}\t\t{error:E2}");

            }
            Console.WriteLine($"\nМаксимальная ошибка: {maxError:E2} при x = {maxErrorX:F2}");
        }

        static double LagrangeInterpolation(double x, List<double> xNodes, List<double> yNodes)
        {
            double result = 0;
            int n = xNodes.Count;

            for (int i = 0; i < n; i++)
            {
                double term = yNodes[i];

                for (int j = 0; j < n; j++)
                {
                    if (j != i)
                    {
                        term *= (x - xNodes[j]) / (xNodes[i] - xNodes[j]);
                    }
                }
                result += term;
            }

            return result;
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
