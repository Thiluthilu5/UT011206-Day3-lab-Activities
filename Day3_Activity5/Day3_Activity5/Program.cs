// See https://aka.ms/new-console-template for more information
using System;
internal class program 
{
    static void Main(string[] args)
    {
        int choice;

        do
        {
           
            Console.WriteLine("===== MENU =====");
            Console.WriteLine("1. Say Hello");
            Console.WriteLine("2. Say Goodbye");
            Console.WriteLine("3. Exit");
            Console.Write("Enter your choice: ");

           
            choice = Convert.ToInt32(Console.ReadLine());

            
            switch (choice)
            {
                case 1:
                    Console.WriteLine("Hello!");
                    break;

                case 2:
                    Console.WriteLine("Goodbye!");
                    break;

                case 3:
                    Console.WriteLine("Exiting program...");
                    break;

                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }

            Console.WriteLine();

        } while (choice != 3);

        Console.ReadLine();
    }
}
