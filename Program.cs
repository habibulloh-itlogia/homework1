using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using System.Text.RegularExpressions;


namespace конс
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(MathUtils.Factorial(10));
        }
    }
    static class MathUtils
    {
        public static int Factorial(int ans)
        {
            int p = 1;
            for (int i = 1; i <= ans; i++)
            {
                p *= i;
            }
            return p;
        }
        public static bool Iseasy(int ans)
        {
            for (int i = 2; i <= Math.Sqrt(ans); i++)
            {
                if (ans % i == 0)
                {
                    return false;
                }
            }
            return true;

        }
        public static int NOD(int a, int b)
        {
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return Math.Abs(a);
        }
        public static int NOK(int a, int b)
        {
            return a * b / NOD(a, b);
        }
        public static bool Iseven(int a)
        {
            if (a % 2 == 0) return true;
            else return false;
        }
    }
    static class TemperatureConverter
    {
        public static decimal C_in_F(decimal C)
        {
            return C * (9 / 5) + 32;
        }
        public static decimal F_in_C(decimal F)
        {
            return (F - 32) * (5 / 9);
        }
        public static decimal C_in_K(decimal C)
        {
            return C + (decimal)(273.15);
        }
        public static decimal K_in_C(decimal K)
        {
            return K - (decimal)(273.15);
        }
        public static decimal F_in_K(decimal F)
        {
            return (F - 32) * (5 / 9) + (decimal)273.15;
        }
        public static decimal K_in_F(decimal K)
        {
            return (K - (decimal)273.15) * (9 / 5) + 32;
        }
    }
    class Person {
        private string name;
        private int age;
        static int Population = 0;
        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        public int Age
        {
            get { return age; }
            set { age = value; }
        }
        public Person(string Name, int Age)
        {
            this.Name = Name;
            this.Age = Age;
            Population++;
        }
    } 
    class Ractangle
    {
        private int width, height;
        static int Population = 0;
        public int Width
        {
            get { return Width; }
            set { Width = value; }
        }
        public int Height
        {
            get { return Height; }
            set { Height = value; }
        }
        public Ractangle(int Width, int Height)
        {
            this.Width = Width;
            this.Height = Height;
        }
        public int Ploshad(int a, int b)
        {
            return a * b;
        }
        public int Perimetr(int a, int b)
        {
            return (a + b) / 2;
        }
        public bool IsSquare(int a, int b)
        {
            return a == b;
        }
    }
    class Book
    {
        private string title, author;
        private int page;
        static int TotalBooks = 0;
        public string Title
        {
            get { return title; }
            set { title = value; }
        }
        public string Author
        {
            get { return author; }
            set { author = value; }
        }
        public int Page
        {
            get { return page; }
            set { page = value; }
        }
        public Book(string Title, string Author, int Page)
        {
            this.Title = Title;
            this.Author = Author;
            this.Page = Page;
            TotalBooks++;
        }
        public bool IsLongBook(int Page)
        {
            return Page > 300;
        }
    }
    class Point3D
    {
        private double x = 0, y = 0, z = 0;
        public double X
        {
            get { return x; }
            set { x = value; }
        }
        public double Y
        {
            get { return y; }
            set { y = value; }
        }
        public double Z
        {
            get { return z; }
            set { z = value; }
        }
        public Point3D(double X, double Y, double Z)
        {
            this.X = X;
            this.Y = Y;
            this.Z = Z;
        }
        public double DistanceTo(Point3D point3D)
        {
            double dx = X - point3D.X;
            double dy = Y - point3D.Y;
            double dz = Z - point3D.Z;
            return Math.Sqrt(dx * dx + dy * dy + dz * dz);
        }
    }
    class Counter
    {
        static public int Count = 0;
        public void Increment()
        {
            Count++;
        }
        public void Reset()
        {
            Count = 0;
        }
    }
    static class DateUtils
    {
        public static bool IsLeapYear(int year)
        {
            return DateTime.IsLeapYear(year);
        }
        public static int GetDaysInMonth(int year, int month)
        {
            return DateTime.DaysInMonth(year, month);
        }
        public static int CalculateAge(DateTime birthDate)
        {
            DateTime today = DateTime.Today;
            int age = today.Year - birthDate.Year;
            return age;
        }
        public static string GetDayOfWeek(DateTime date)
        {
            return date.DayOfWeek.ToString();
        }

    }
    class Account
    {
        private string owner;
        private decimal balance = 0;
        public string Owner
        {
            get { return owner; }
            set { owner = value; }
        }
        public decimal Balance
        {
            get { return balance; }
            private set { balance = value; }
        }
        public Account(string Owner, decimal Balance)
        {
            this.Owner = Owner;
            if(Balance > 0)
            {
                this.Balance = Balance;
            }
        }
        public void Deposit(decimal money)
        {
            Balance += money;
        }
        public void Withdraw(decimal money)
        {
            if(money <= Balance && money > 0)
            {
                Balance -= money;
            }
        }
    }
    static class StringFormatter
    {
        public static string TitleCase(string str)
        {
            return CultureInfo.CurrentCulture.TextInfo.ToTitleCase(str.ToLower());
        }
        public static string ToSnakeCase(string str)
        {
            string lower = str.ToLower();
            return System.Text.RegularExpressions.Regex.Replace(lower, @"\s+", "_");
        }
        public static bool IsPalindrome(string str)
        {
            string reversed = new string(str.Reverse().ToArray());
            return str == reversed;
        }
        public static string Reverse(string str)
        {
            return new string(str.Reverse().ToArray());
        }
    }
}
