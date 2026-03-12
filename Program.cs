using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace String_Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // String Manipulation
            string name = "John Doe"; // Original string
            name = name.ToUpper(); // Convert to uppercase
            string greeting = "Hello, " + name + "! Welcome to the C# programming world."; //Concatenate strings 
            string quote = "The only way to do great work is to love what you do. - Steve Jobs\n" +"Trying new programs.\n\t And follow through."; // Escape characters
            Console.WriteLine(greeting); // Display the greeting message
            Console.ReadLine(); // Wait for user input before closing the console
            Console.WriteLine(quote); // Display the quote with escape characters
            Console.ReadLine(); // Wait for user input before closing the console

            StringBuilder stringBuilder = new StringBuilder(); // Using StringBuilder for efficient string manipulation
            stringBuilder.Append("This is a string built using StringBuilder.\n  I hope evething work oky with the program.\n\t Thank you "); //Append strings to the StringBuilder  
            Console.WriteLine(stringBuilder.ToString()); // Display the string built using StringBuilder
            Console.ReadLine(); // Wait for user input before closing the console





        }
    }
}
