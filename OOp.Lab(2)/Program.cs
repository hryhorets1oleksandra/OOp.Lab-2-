// See https://aka.ms/new-console-template for more information
//1 завдання

using System;

namespace Tasks
{
    class CheckNumber
    {
        static void Main()
        {
            // 1 завдання
            Console.WriteLine();
            int x = 5;
            if (x > 0)
            {
                Console.WriteLine("x is positive");
            }
            else if (x < 0)
            {
                Console.WriteLine("x is negative");
            }
            else
            {
                Console.WriteLine("x is zero");
            }

           
            LeapYear.Run();
            IncomeTaxCalculator.Run();
            VowelCheck.Run();
            LargestNumber.Run();
            TeenagerCheck.Run();
            EvenOddCheck.Run();
            TriangleType.Run();
        }

        //2 завдання
        class LeapYear
        {
            public static void Run()
            {
                Console.Write("Введіть рік: ");
                int year = int.Parse(Console.ReadLine());

                if (year % 4 == 0)
                {
                    if (year % 100 == 0)
                    {
                        if (year % 400 == 0)
                        {
                            Console.WriteLine($"{year} is a leap year.");
                        }
                        else
                        {
                            Console.WriteLine($"{year} is not a leap year.");
                        }
                    }
                    else
                    {
                        Console.WriteLine($"{year} is a leap year.");
                    }
                }
                else
                {
                    Console.WriteLine($"{year} is not a leap year.");
                }
            }
        }

        //3 завдання
        class IncomeTaxCalculator
        {
            public static void Run()
            {
                Console.Write("Enter your annual income: ");
                double income = double.Parse(Console.ReadLine() ?? "0");
                double tax = 0;

                if (income <= 100000)
                {
                    tax = income * 0.10; 
                }
                else if (income <= 250000)
                {
                    tax = income * 0.15; 
                }
                else if (income <= 500000)
                {
                    tax = income * 0.20; 
                }
                else
                {
                    tax = income * 0.25; 
                }

                Console.WriteLine($"Tax amount: {tax} ");
            }
        }

        //4 завдання
        class VowelCheck
        {
            public static void Run()
            {
                Console.Write("Enter a letter: ");
                string letter = Console.ReadLine()?.ToUpper();
                if (letter == "A" || letter == "E" || letter == "I" || letter == "O" || letter == "U" || letter == "Y")
                {
                    Console.WriteLine($"{letter} is a vowel.");
                }
                else
                {
                    Console.WriteLine($"{letter} is a consonant.");
                }

                Console.WriteLine();
                string testLetter = "F";
                if (testLetter == "A" || testLetter == "E" || testLetter == "I" || testLetter == "O" || testLetter == "U" || testLetter == "Y")
                {
                    Console.WriteLine($"{testLetter} is a vowel.");
                }
                else
                {
                    Console.WriteLine($"{testLetter} is a consonant.");
                }
            }
        }

        //5 завдання
        class LargestNumber
        {
            public static void Run()
            {
                Console.Write("Enter a number1: ");
                int num1 = int.Parse(Console.ReadLine() ?? "0");

                Console.Write("Enter a number2: ");
                int num2 = int.Parse(Console.ReadLine() ?? "0");

                Console.Write("Enter a number3: ");
                int num3 = int.Parse(Console.ReadLine() ?? "0");

                if (num1 >= num2 && num1 >= num3)
                {
                    Console.WriteLine($"{num1} is the largest number.");
                }
                else if (num2 >= num1 && num2 >= num3)
                {
                    Console.WriteLine($"{num2} is the largest number.");
                }
                else
                {
                    Console.WriteLine($"{num3} is the largest number.");
                }
            }
        }
        //6 завдання
        class TeenagerCheck
        {
            public static void Run()
            {

                Console.WriteLine();
                int age = 20;

                if (age >= 12 && age <= 18)
                {
                    Console.WriteLine("You are a teenager.");
                }
                else
                {
                    Console.WriteLine("You are not a teenager.");
                }
            }
        }

        //7 завдання
        class EvenOddCheck
        {
            public static void Run()
            {
                Console.Write("Введіть число: ");
                int num = int.Parse(Console.ReadLine() ?? "0");

                if (num % 2 == 0)
                {
                    Console.WriteLine($"{num} is even.");
                }
                else
                {
                    Console.WriteLine($"{num} є odd.");
                }

                if (num % 3 == 0)
                {
                    Console.WriteLine($"{num} divided into 3.");
                }
                else
                {
                    Console.WriteLine($"{num} not divided into  3.");
                }
            }
        }

        //8 завдання
        class TriangleType
        {
            public static void Run()
            {

                Console.Write("Enter the side of the triangle a : ");
                int a = int.Parse(Console.ReadLine());

                Console.Write("Enter the side of the triangle b : ");
                int b = int.Parse(Console.ReadLine());

                Console.Write("Enter the side of the triangle c : ");
                int c = int.Parse(Console.ReadLine());

                if (a > b && c > a)
                {
                    Console.WriteLine($"The side c: {c} is the largest side of the triangle.");
                }
                else if (b > a && c > b)
                {
                    Console.WriteLine($"The side c: {c} is the largest side of the triangle.");
                }
                else
                {
                    Console.WriteLine($"The side a: {a} is the largest side of the triangle.");
                }
            }
        }
    }
}