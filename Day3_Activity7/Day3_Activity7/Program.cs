// See https://aka.ms/new-console-template for more information
using System;
internal class program
{
  static void Main(string[] args)
    {
        for (int i = 1; i <= 50; i++)
        {
           
            if (i % 2 == 0)
            {
               
                continue;
            }

            
            Console.WriteLine(i);
        }

        Console.ReadLine();
    }
}