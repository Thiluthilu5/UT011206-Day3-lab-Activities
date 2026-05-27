// See https://aka.ms/new-console-template for more information
using System;
internal class program
{
    static void Main(string[] args)
    {

        for (int row = 1; row <= 5; row++)
        {
           
            for (int col = 1; col <= row; col++)
            {
                Console.Write("*");
            }

            
            Console.WriteLine();
        }

        Console.ReadLine();
    }
}