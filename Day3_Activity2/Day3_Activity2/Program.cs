// See https://aka.ms/new-console-template for more information
using System;
using static System.Runtime.InteropServices.JavaScript.JSType;
internal class progrm
{
    static void Main(string[] args)
    {
        Console.Write("Enter a Number :");
        int Number = Convert.ToInt32(Console.ReadLine());

        for (int i = 0; i <= 12; i++)
        {
            Console.WriteLine(Number + " x " + i + " = " + (Number * i));
        }
        Console.ReadLine();
    }
}
