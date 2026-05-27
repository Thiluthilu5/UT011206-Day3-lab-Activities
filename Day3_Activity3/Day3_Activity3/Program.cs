// See https://aka.ms/new-console-template for more information
using System;
internal class program
{
    static void Main(string[] args)
    {
        Console.Write("Enter a positive integer: ");
        int N = Convert.ToInt32(Console.ReadLine());

        int sum = 0;
        int i = 1;

       
        while (i <= N)
        {
            sum += i;
            i++;
        }

        Console.WriteLine("The sum from 1 to " + N + " is: " + sum);

        Console.ReadLine();
    }
}
