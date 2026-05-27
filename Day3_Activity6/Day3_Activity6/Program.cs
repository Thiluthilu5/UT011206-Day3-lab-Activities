// See https://aka.ms/new-console-template for more information
using System;
internal class program
{
    static void Main(string[] args)
    {
        Console.Write("Enter a number: ");
        int userNumber = Convert.ToInt32(Console.ReadLine());

       
        for (int i = 1; i <= 1000; i++)
        {
           
            if (i % userNumber == 0)
            {
                Console.WriteLine(i + " is the first multiple of " + userNumber);

               
                break;
            }
        }

        Console.ReadLine();
    }
}