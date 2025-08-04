using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Activity_23
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Hardcoded correct username and password
            string correctUsername = "admin";
            string correctPassword = "1234";

            string Username;
            string Password;

            while (true)
            {
                // Ask for username
                Console.Write("Enter username: ");
                Username = Console.ReadLine();

                // Ask for password
                Console.Write("Enter password: ");
                Password = Console.ReadLine();

                // Check if both username and password are correct
                if (Username == correctUsername && Password == correctPassword)
                {
                    Console.WriteLine("Login successful");
                    break; // Exit the loop
                }
                else
                {
                    Console.WriteLine("Try again");
                }
            }
        }
    }
}
