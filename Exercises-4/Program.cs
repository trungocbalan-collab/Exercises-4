using System;
using System.Text;

namespace BaitapCSLT
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            BT1();
            BT2();
            BT3();
            BT4();
            BT5();
            BT6();
            BT7();
            BT8();
            BT9();
            BT10();
            BT11();
            BT12();
            BT13();
            BT14();
            BT15();
         


            Console.ReadKey();
        }

        static void BT1()
        {
            Console.WriteLine("BT1:Write a C# Sharp program that takes two numbers as input and performs an operation (+,-,*,x,/) on them and displays the result of that operation.");
            int x, y;
            char operation;
            Console.Write("Input first number: ");
            x = Convert.ToInt32(Console.ReadLine());
            Console.Write("Input operation: ");
            operation = Convert.ToChar(Console.ReadLine());
            Console.Write("Input second number: ");
            y = Convert.ToInt32(Console.ReadLine());
            if (operation == '+')
                Console.WriteLine("{0} + {1} = {2}", x, y, x + y);
            else if (operation == '-')
                Console.WriteLine("{0} - {1} = {2}", x, y, x - y);
            else if ((operation == 'x') || (operation == '*'))
                Console.WriteLine("{0} * {1} = {2}", x, y, x * y);
            else if (operation == '/')  
                Console.WriteLine("{0} / {1} = {2}", x, y, (double)x / y);
            else
                Console.WriteLine("Wrong Character");
        }

        static void BT2()
        {
            Console.WriteLine("BT2:Write a C# Sharp program to display certain values of the function x = y2+ 2y + 1 (using integer numbers for y, ranging from -5 to +5)");
            Console.WriteLine("Bang gia tri cua ham so x = y^2 + 2y + 1");
            Console.WriteLine("---------------------------------------");
            Console.WriteLine("{0,10} | {1,10}", "y", "x");
            Console.WriteLine("---------------------------------------");
            for (int y = -5; y <= 5; y++)
            {
                int x = (y * y) + (2 * y) + 1;

                Console.WriteLine("{0,10} | {1,10}", y, x);
            }
        }

        static void BT3()
        {
            Console.WriteLine("BT3:Write a C# Sharp program that takes distance and time (hours, minutes,seconds) as input and displays speed in kilometers per hour (km/h) and\r\nmiles per hour (miles/h).");
            float distance;
            float hour, min, sec;
            float timeSec;
            float mps, kph, mph;

            Console.Write("Nhap quang duong (met): ");
            distance = Convert.ToSingle(Console.ReadLine());

            Console.Write("Nhap thoi gian - Gio: ");
            hour = Convert.ToSingle(Console.ReadLine());

            Console.Write("Nhap thoi gian - Phut: ");
            min = Convert.ToSingle(Console.ReadLine());

            Console.Write("Nhap thoi gian - Giay: ");
            sec = Convert.ToSingle(Console.ReadLine());
            timeSec = (hour * 3600) + (min * 60) + sec;
            mps = distance / timeSec;
            kph = (distance / 1000.0f) / (timeSec / 3600.0f);
            mph = kph / 1.609f;
            Console.WriteLine("Ket qua:");
            Console.WriteLine("Toc do (m/s) la: {0}", mps);
            Console.WriteLine("Toc do (km/h) la: {0}", kph);
            Console.WriteLine("Toc do (mph) la: {0}", mph);
        }

        static void BT4()
        {
            Console.WriteLine("BT4:Write a C# Sharp program that takes the radius of a sphere as input and calculates and displays the surface and volume of the sphere. V =4/3*π*r3");
            float r;
            float pi = 3.1415926535f;
            Console.Write("Radius: ");
            r = Convert.ToSingle(Console.ReadLine());
            Console.WriteLine("Surface area of the sphere: " + 4 * pi * (r * r));
            Console.WriteLine("Volume of the sphere: " + 4f / 3f * pi * (r * r * r));
        }

        static void BT5()
        {
            Console.WriteLine("BT5:Write a C# Sharp program that takes a character as input and checks if it is a vowel, a digit, or any other symbol.");
            char symbol;
            Console.Write("Input a symbol: ");
            symbol = Convert.ToChar(Console.ReadLine());
            if ((symbol == 'a') || (symbol == 'e') || (symbol == 'i') ||
                (symbol == 'o') || (symbol == 'u'))
            {
                Console.WriteLine("It's a lowercase vowel.");
            }
            else if ((symbol >= '0') && (symbol <= '9'))
            {
                Console.WriteLine("It's a digit.");
            }
            else
            {
                Console.Write("It's another symbol.");
            }
        }

        static void BT6()
        {
            Console.WriteLine("BT6:Write a C# Sharp program that takes a character as input and checks if it is an uppercase letter, a lowercase letter, a digit, or any other symbolWrite a program to check whether a triangle is Equilateral, Isosceles or Scalene..");
            float a, b, c;
            Console.Write("Nhập cạnh a: ");
            a = Convert.ToSingle(Console.ReadLine());
            Console.Write("Nhập cạnh b: ");
            b = Convert.ToSingle(Console.ReadLine());
            Console.Write("Nhập cạnh c: ");
            c = Convert.ToSingle(Console.ReadLine());
            if (a + b > c && a + c > b && b + c > a)
            {
                if (a == b && b == c)
                {
                    Console.WriteLine("Tam giác đều");
                }
                else if (a == b || b == c || a == c)
                {
                    Console.WriteLine("Tam giác cân");
                }
                else
                {
                    Console.WriteLine("Tam giác thường");
                }
            }
            else
            {
                Console.WriteLine("Không phải là tam giác");
            }
        }

        static void BT7()
        {
            Console.WriteLine("BT7:Write a program to read 10 numbers and find their average and sum.");
            float sum = 0;
            for (int i = 0; i < 10; i++)
            {
                Console.Write("Enter number {0}: ", i + 1);
                sum += Convert.ToSingle(Console.ReadLine());
            }
            float average = sum / 10;
            Console.WriteLine("Sum: {0}", sum);
            Console.WriteLine("Average: {0}", average);
        }

        static void BT8()
        {
            Console.WriteLine("BT8:3. Write a program to display the multiplication table of a given integer.");
            int n;
            Console.Write("Enter an integer: ");
            n = Convert.ToInt32(Console.ReadLine());
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine("{0} x {1} = {2}", n, i, n * i);
            }
        }


        static void BT9()
        {
            Console.WriteLine("BT9:Write a program to display a pattern like triangles with a number.");
            int n;
            Console.Write("Input number of rows : ");
            n = Convert.ToInt32(Console.ReadLine());

            for (int i = 1; i <= n; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write(j);
                }
                Console.WriteLine();
            }
        }


        static void BT10()
        {
            Console.WriteLine("BT10:Input number of rows :Write a program to display the n terms of harmonic series and their\r\nsum. 1 + 1/2 + 1/3 + 1/4 + 1/5 ... 1/n terms.");
            int n;
            Console.Write("Input the number of terms : ");
            n = Convert.ToInt32(Console.ReadLine());
            float sum = 0;
            for (int i = 1; i <= n; i++)
            {
                Console.Write("1/{0}", i);
                if (i != n)
                {
                    Console.Write(" + ");
                }
                sum += 1.0f / i;
            }

            Console.WriteLine("Sum = {0}", sum);
        }

        static void BT11()
        {
            Console.WriteLine("BT11:Write a program to find the ‘perfect’ numbers within a given number range.");
            int start, end;
            Console.Write("Enter the start of the range: ");
            start = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter the end of the range: ");
            end = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Perfect numbers in the range [{0}, {1}]:", start, end);
            for (int i = start; i <= end; i++)
            {
                int sum = 0;
                for (int j = 1; j < i; j++)
                {
                    if (i % j == 0)
                    {
                        sum += j;
                    }
                }
                if (sum == i)
                {
                    Console.Write("{0} ", i);
                }
            }
            Console.WriteLine();
        }


        static void BT12()
        {
            Console.WriteLine("BT12: Write a program to determine whether a given number is prime or not.");
            int n;
            Console.Write("Enter a number: ");
            n = Convert.ToInt32(Console.ReadLine());
            bool isPrime = true;
            if (n <= 1)
            {
                isPrime = false;
            }
            else
            {
                for (int i = 2; i <= Math.Sqrt(n); i++)
                {
                    if (n % i == 0)
                    {
                        isPrime = false;
                        break;
                    }
                }
            }
            if (isPrime)
            {
                Console.WriteLine("{0} is a prime number.", n);
            }
            else
            {
                Console.WriteLine("{0} is not a prime number.", n);
            }
        }


        static void BT13()
        {
            Console.WriteLine("BT13:Write a C# Sharp program to check whether a given number is even or odd");
            int n;
            Console.Write("Enter a number: ");
            n = Convert.ToInt32(Console.ReadLine());
            if (n % 2 == 0)
            {
                Console.WriteLine("{0} is an even number.", n);
            }
            else
            {
                Console.WriteLine("{0} is an odd number.", n);
            }
        }


        static void BT14()
        {
            Console.WriteLine("BT14: Write a C# Sharp program to find the largest of three numbers.");
            int a, b, c;
            Console.Write("Enter the first number: ");
            a = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter the second number: ");
            b = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter the third number: ");
            c = Convert.ToInt32(Console.ReadLine());

            int largest = a;
            if (b > largest)
            {
                largest = b;
            }
            if (c > largest)
            {
                largest = c;
            }

            Console.WriteLine("The largest number is: {0}", largest);
        }


        static void BT15()
        {
            Console.WriteLine("BT15:Write a C# Sharp program to accept a coordinate point in an XY ncoordinate system and determine in which quadrant the coordinate npoint lies");
            int x, y;
            Console.Write("Enter the x-coordinate: ");
            x = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter the y-coordinate: ");
            y = Convert.ToInt32(Console.ReadLine());

            if (x > 0 && y > 0)
            {
                Console.WriteLine("The point lies in the first quadrant.");
            }
            else if (x < 0 && y > 0)
            {
                Console.WriteLine("The point lies in the second quadrant.");
            }
            else if (x < 0 && y < 0)
            {
                Console.WriteLine("The point lies in the third quadrant.");
            }
            else if (x > 0 && y < 0)
            {
                Console.WriteLine("The point lies in the fourth quadrant.");
            }
            else
            {
                Console.WriteLine("The point lies on one of the axes.");
            }
        }
          
     }
}