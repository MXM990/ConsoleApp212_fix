using res_user;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp212
{
    public class Report : User
    {
        public Report(string username, string password) : base(username, password)
        {
        }

        public override void ShowMenu()
        {
            while (true)
            {
                Console.WriteLine("\n--- Manager Menu ---");
                Console.WriteLine("1. show Report");
                Console.WriteLine("2. Logout");
                Console.Write("Enter your choice: ");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    read_data();
                }
                else if (choice == "2")
                {
                    Console.WriteLine("Logging out...");
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid choice, please try again.");
                }
            }
        }
        public void read_data()
        {
            string[] a = File.ReadAllLines("mxm.txt");

            for (int i = 0; i < a.Length; i++)
            {
                Console.WriteLine(a[i]);
            }
        }
        public override string GetRole()
        {
            return "Report";
        }
    }
}
