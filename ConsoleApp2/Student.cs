using System;
using System.Diagnostics;
using System.Reflection;

namespace ConsoleApp2
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Gender Gender { get; set; }
        public Grade Grade { get; set; }

        public void DisplayInfo()
        {
            Console.WriteLine("\n---- Student Info ----");
            Console.WriteLine($"ID: {Id}");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Gender: {Gender}");
            Console.WriteLine($"Grade: {Grade}");
        }
    }
}
