using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MathLibraryYacenko
{
    public class Calculator
    {
        public static double Add(double x, double y)
        {
            return x + y;
        }

        public static double Substract (double x, double y)
        {
            return y - x;
        }

        public static double Multiply(double x, double y)
        {
            return (x * y);
        }

        public static double Divide(double x, double y)
        {
            if (y == 0)
            {
                Console.WriteLine("Ошибка: " + new DivideByZeroException("На ноль делить нельзя"));
            }

            return x / y;
        }

        public static double Power(double x, double power)
        {
            return Math.Pow(x, power);
        }
        // 15х14х13х12х11х10х9х7х6х5х4х3х2х1
        public static double Factorial(int n)
        {
            int sum = 1;
            if(n > 0)
            {
                for(int i = 1; i <= n; i++)
                {
                    sum = sum * i; 
                }
            
            }
            return sum;
        }
        public static void SolveQuadratic(double a, double b, double c, out double? x1, out double? x2)
        {
            double discriminant = b * b - 4 * a * c;
            if (a == 0)
            {
                if (b != 0)
                {
                    x1 = -c / b;
                    x2 = null;
                }
                else
                {
                    x1 = null;
                    x2 = null;
                }
                return;
            }
            if (discriminant > 0)
            {
                x1 = (-b + Math.Sqrt(discriminant)) / (2 * a);
                x2 = (-b - Math.Sqrt(discriminant)) / (2 * a);
            }
            else if (discriminant == 0)
            {
                x1 = -b / (2 * a);
                x2 = null;
            }
            else
            {
                x1 = null;
                x2 = null;
            }
        }
        public static bool IsPrime(int number)
        {
            if (number <= 1) return false;
            if (number <= 3) return true;
            if (number % 2 == 0 || number % 3 == 0) return false;
            int j = (int)Math.Sqrt(number);

            for (long i = 2; i <= j; i++) 
            {
                if (number % i == 0) return false;
            }
            return true;
        }

        // более масштабируемый код
        // Вычисление площади круга
        public static double CalculateCircleArea(double radius)
        {
            if (radius < 0)
                throw new ArgumentException("Радиус не может быть отрицательным");

            return Math.PI * Math.Pow(radius, 2);
        }

        // Вычисление длины окружности
        public static double CalculateCircleCircumference(double radius)
        {
            if (radius < 0)
                throw new ArgumentException("Радиус не может быть отрицательным");

            return 2 * Math.PI * radius;
        }

        // Цельсий в Фаренгейт
        public static double CelsiusToFahrenheit(double celsius)
        {
            return (celsius * 9 / 5) + 32;
        }

        // Фаренгейт в Цельсий
        public static double FahrenheitToCelsius(double fahrenheit)
        {
            return (fahrenheit - 32) * 5 / 9;
        }

        // Цельсий в Кельвин
        public static double CelsiusToKelvin(double celsius)
        {
            return celsius + 273.15;
        }

        // Кельвин в Цельсий
        public static double KelvinToCelsius(double kelvin)
        {
            return kelvin - 273.15;
        }

        // Полная конвертация между всеми системами
        public static void ConvertTemperature(double value, string fromUnit, string toUnit)
        {
            double result = 0;
            string from = fromUnit.ToLower();
            string to = toUnit.ToLower();

            // Конвертируем в Цельсий сначала
            double celsius = from switch
            {
                "c" or "celsius" => value,
                "f" or "fahrenheit" => FahrenheitToCelsius(value),
                "k" or "kelvin" => KelvinToCelsius(value),
                _ => throw new ArgumentException("Неизвестная единица измерения")
            };

            // Затем конвертируем в целевую единицу
            result = to switch
            {
                "c" or "celsius" => celsius,
                "f" or "fahrenheit" => CelsiusToFahrenheit(celsius),
                "k" or "kelvin" => CelsiusToKelvin(celsius),
                _ => throw new ArgumentException("Неизвестная единица измерения")
            };

            Console.WriteLine($"{value}°{fromUnit} = {result:F2}°{toUnit}");
        }

        // Расчет гипотенузы по двум катетам
        public static double CalculateHypotenuse(double a, double b)
        {
            if (a <= 0 || b <= 0)
                throw new ArgumentException("Длины сторон должны быть положительными");

            return Math.Sqrt(Math.Pow(a, 2) + Math.Pow(b, 2));
        }

        // Расчет площади прямоугольного треугольника
        public static double CalculateRightTriangleArea(double a, double b)
        {
            if (a <= 0 || b <= 0)
                throw new ArgumentException("Длины сторон должны быть положительными");

            return (a * b) / 2;
        }

        // Проверка на прямоугольный треугольник
        public static bool IsRightTriangle(double a, double b, double c)
        {
            double[] sides = { a, b, c };
            Array.Sort(sides);

            // Теорема Пифагора
            return Math.Abs(Math.Pow(sides[2], 2) - (Math.Pow(sides[0], 2) + Math.Pow(sides[1], 2))) < 0.0001;
        }
    }
}
