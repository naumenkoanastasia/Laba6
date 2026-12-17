
using System;
using System.Numerics;

namespace ExceptionsLab
{
    public interface IMyNumber<T> where T : IMyNumber<T>
    {
        T Add(T b);
        T Subtract(T b);
        T Multiply(T b);
        T Divide(T b);
    }

    public class MyFrac : IMyNumber<MyFrac>, IComparable<MyFrac>
    {
        public BigInteger nom;
        public BigInteger denom;

        public MyFrac(BigInteger nom, BigInteger denom)
        {
            if (denom == 0)
                throw new InvalidFractionException();

            BigInteger gcd = BigInteger.GreatestCommonDivisor(
                BigInteger.Abs(nom), BigInteger.Abs(denom));

            this.nom = nom / gcd;
            this.denom = denom / gcd;

            if (this.denom < 0)
            {
                this.nom = -this.nom;
                this.denom = -this.denom;
            }
        }

        public MyFrac(int nom, int denom)
            : this(new BigInteger(nom), new BigInteger(denom))
        {
        }

        public MyFrac(int number) : this(number, 1)
        {
        }

        public MyFrac Add(MyFrac other)
        {
            if (other == null)
                throw new ArgumentNullException(nameof(other));

            return new MyFrac(
                nom * other.denom + denom * other.nom,
                denom * other.denom
            );
        }

        public MyFrac Subtract(MyFrac other)
        {
            if (other == null)
                throw new ArgumentNullException(nameof(other));

            return new MyFrac(
                nom * other.denom - denom * other.nom,
                denom * other.denom
            );
        }

        public MyFrac Multiply(MyFrac other)
        {
            if (other == null)
                throw new ArgumentNullException(nameof(other));

            return new MyFrac(
                nom * other.nom,
                denom * other.denom
            );
        }

        public MyFrac Divide(MyFrac other)
        {
            if (other == null)
                throw new ArgumentNullException(nameof(other));

            if (other.nom == 0)
                throw new FractionDivisionException();

            return new MyFrac(
                nom * other.denom,
                denom * other.nom
            );
        }

        public int CompareTo(MyFrac other)
        {
            if (other == null)
                throw new ArgumentNullException(nameof(other));

            return (nom * other.denom).CompareTo(
                other.nom * denom);
        }

        public override string ToString()
        {
            return nom + "/" + denom;
        }
    }

    public class MyComplex : IMyNumber<MyComplex>
    {
        public double re;
        public double im;

        public MyComplex(double re, double im)
        {
            this.re = re;
            this.im = im;
        }

        public MyComplex(double re) : this(re, 0)
        {
        }

        public MyComplex Add(MyComplex other)
        {
            if (other == null)
                throw new ArgumentNullException(nameof(other));

            return new MyComplex(re + other.re, im + other.im);
        }

        public MyComplex Subtract(MyComplex other)
        {
            if (other == null)
                throw new ArgumentNullException(nameof(other));

            return new MyComplex(re - other.re, im - other.im);
        }

        public MyComplex Multiply(MyComplex other)
        {
            if (other == null)
                throw new ArgumentNullException(nameof(other));

            return new MyComplex(
                re * other.re - im * other.im,
                re * other.im + im * other.re
            );
        }

        public MyComplex Divide(MyComplex other)
        {
            if (other == null)
                throw new ArgumentNullException(nameof(other));

            double denominator = other.re * other.re +
                                 other.im * other.im;

            if (denominator == 0)
                throw new ComplexDivisionException();

            return new MyComplex(
                (re * other.re + im * other.im) / denominator,
                (im * other.re - re * other.im) / denominator
            );
        }

        public override string ToString()
        {
            if (im == 0)
                return re.ToString();

            if (re == 0)
                return im + "i";

            if (im > 0)
                return re + "+" + im + "i";

            return re + "" + im + "i";
        }
    }

    public class MyVector2D : IMyNumber<MyVector2D>
    {
        public double x;
        public double y;

        public MyVector2D(double x, double y)
        {
            this.x = x;
            this.y = y;
        }

        public MyVector2D Add(MyVector2D other)
        {
            if (other == null)
                throw new ArgumentNullException(nameof(other));

            return new MyVector2D(x + other.x, y + other.y);
        }

        public MyVector2D Subtract(MyVector2D other)
        {
            if (other == null)
                throw new ArgumentNullException(nameof(other));

            return new MyVector2D(x - other.x, y - other.y);
        }

        public MyVector2D Multiply(MyVector2D other)
        {
            if (other == null)
                throw new ArgumentNullException(nameof(other));

            return new MyVector2D(x * other.x, y * other.y);
        }

        public MyVector2D Divide(MyVector2D other)
        {
            if (other == null)
                throw new ArgumentNullException(nameof(other));

            if (other.x == 0 || other.y == 0)
                throw new DivisionByZeroMyNumberException(
                    "Координати дільника не можуть дорівнювати нулю.");

            return new MyVector2D(x / other.x, y / other.y);
        }

        public override string ToString()
        {
            return "(" + x + ", " + y + ")";
        }
    }

    public class Task2
    {
        static void TestAPlusBSquare<T>(T a, T b)
            where T : IMyNumber<T>
        {
            Console.WriteLine("\n=== Перевірка (a+b)^2 = a^2+2ab+b^2 ===");

            T aPlusB = a.Add(b);

            Console.WriteLine("Перше число: " + a);
            Console.WriteLine("Друге число: " + b);
            Console.WriteLine("Квадрат суми: " +
                aPlusB.Multiply(aPlusB));

            T result = a.Multiply(a);
            T product = a.Multiply(b);
            product = product.Add(product);

            result = result.Add(product);
            result = result.Add(b.Multiply(b));

            Console.WriteLine("Результат правої частини: " + result);
        }

        static void TestSquaresDifference<T>(T a, T b)
            where T : IMyNumber<T>
        {
            Console.WriteLine("\n=== Перевірка (a-b) = (a^2-b^2)/(a+b) ===");

            T left = a.Subtract(b);
            T squareA = a.Multiply(a);
            T squareB = b.Multiply(b);

            T numerator = squareA.Subtract(squareB);
            T denominator = a.Add(b);
            T right = numerator.Divide(denominator);

            Console.WriteLine("Ліва частина: " + left);
            Console.WriteLine("Права частина: " + right);
        }

        static void TestFractionDivision()
        {
            MyFrac dividend = new MyFrac(1, 2);

            while (true)
            {
                try
                {
                    Console.WriteLine("\nДілення дробів.");
                    Console.WriteLine("Перший дріб: " + dividend);

                    Console.Write("Введіть чисельник дільника: ");
                    BigInteger nom = BigInteger.Parse(Console.ReadLine());

                    Console.Write("Введіть знаменник дільника: ");
                    BigInteger denom = BigInteger.Parse(Console.ReadLine());

                    MyFrac divisor = new MyFrac(nom, denom);

                    Console.WriteLine("Результат: " +
                        dividend.Divide(divisor));

                    break;
                }
                catch (FractionDivisionException ex)
                {
                    Console.WriteLine(ex.Message);
                    Console.WriteLine("Спробуйте ввести інший дріб.");
                }
                catch (InvalidFractionException ex)
                {
                    Console.WriteLine(ex.Message);
                    Console.WriteLine("Спробуйте ще раз.");
                }
                catch (FormatException)
                {
                    Console.WriteLine("Потрібно вводити цілі числа.");
                }
            }
        }

        public static void Run()
        {
            Console.WriteLine("\n========== ЗАВДАННЯ 2 ==========");

            // Автоматичне виправлення від'ємного знаменника
            Console.WriteLine("\n=== Автоматична нормалізація дробу ===");

            MyFrac fraction = new MyFrac(1, -2);
            Console.WriteLine("Дріб після виправлення: " + fraction);

            // Перевірка математичних тотожностей
            TestAPlusBSquare(
                new MyFrac(1, 3),
                new MyFrac(1, 6)
            );

            TestAPlusBSquare(
                new MyComplex(1, 3),
                new MyComplex(1, 6)
            );

            TestAPlusBSquare(
                new MyVector2D(1, 3),
                new MyVector2D(1, 6)
            );

            TestSquaresDifference(
                new MyFrac(1, 3),
                new MyFrac(1, 6)
            );

            TestSquaresDifference(
                new MyComplex(1, 3),
                new MyComplex(1, 6)
            );

            TestSquaresDifference(
                new MyVector2D(1, 3),
                new MyVector2D(1, 6)
            );

            // Сортування дробів
            Console.WriteLine("\n=== Сортування дробів ===");

            MyFrac[] fractions =
            {
                new MyFrac(3, 4),
                new MyFrac(1, 2),
                new MyFrac(1, 3),
                new MyFrac(2, 3)
            };

            Array.Sort(fractions);

            foreach (MyFrac item in fractions)
                Console.WriteLine(item);

            // Повторне введення дільника
            TestFractionDivision();

            // Перевірка власного винятку для комплексних чисел
            Console.WriteLine("\n=== Перевірка ділення комплексних чисел ===");

            try
            {
                MyComplex result = new MyComplex(1, 2).Divide(
                    new MyComplex(0, 0));

                Console.WriteLine(result);
            }
            catch (ComplexDivisionException ex)
            {
                Console.WriteLine(ex.Message);
            }

            // Перевірка ділення векторів
            Console.WriteLine("\n=== Перевірка ділення векторів ===");

            try
            {
                MyVector2D result = new MyVector2D(2, 4).Divide(
                    new MyVector2D(0, 0));

                Console.WriteLine(result);
            }
            catch (DivisionByZeroMyNumberException ex)
            {
                Console.WriteLine(ex.Message);
            }

            Console.WriteLine("\nЗавдання 2 завершено.");
        }
    }
}
