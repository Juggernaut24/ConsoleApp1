using System;

namespace HelloWorld
{
    class Program
    {
        static void Main(string[] args)
        {
            const string first_name = "Mehmet";
            const string middle_name = "Mert";
            const string last_name = "Altunay";
            Console.WriteLine("Hello World!");
            Console.WriteLine("Welcome to C# 14.0!"); // this is a comment
            /*
            this is also a comment
            */
            Console.WriteLine(3+3);
            Console.WriteLine("My name is " + first_name +" "+ middle_name +" "+ last_name); // writes my name
        }
    }
}