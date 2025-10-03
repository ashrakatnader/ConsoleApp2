using System;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 1
            Student student = new Student();

            Console.WriteLine("Enter student data");
            int id;
            bool isValidId;
            do
            {
                Console.WriteLine("ID: ");
                isValidId = int.TryParse(Console.ReadLine(), out id);
            } while (!isValidId);
            student.Id = id;
            Console.WriteLine("Name: ");
            student.Name = Console.ReadLine();
            Gender gender;
            bool isGenderParsed;
            do
            {
                Console.WriteLine(" (Male/Female): ");
                isGenderParsed = Enum.TryParse(Console.ReadLine(), true, out gender);
            } while (!isGenderParsed);
            student.Gender = gender;
            Grade grade;
            bool isGradeParsed;
            do
            {
                Console.WriteLine(" (A/B/C/D): ");
                isGradeParsed = Enum.TryParse(Console.ReadLine(), true, out grade);
            } while (!isGradeParsed);
            student.Grade = grade;
            student.DisplayInfo();
            #endregion

            #region 2
            Console.WriteLine("Days of the week:");
            foreach (WeekDays day in Enum.GetValues(typeof(WeekDays)))
            {
                Console.WriteLine(day);
            }
            #endregion

            #region 3
            Person[] people = new Person[3];

            people[0] = new Person("ashraqat", 30);
            people[1] = new Person("Sara", 25);
            people[2] = new Person("mahmoud", 9);
            Console.WriteLine("Details of all persons:");
            foreach (Person person in people)
            {
                Console.WriteLine($"Name: {person.Name}, Age: {person.Age}");
            }

            #endregion

            #region 4
            Console.Write("Enter a season (Spring, Summer, Autumn, Winter): ");
            string s = Console.ReadLine();
            Season season;

            if (Enum.TryParse(s, true, out season))
            {
                switch (season)
                {
                    case Season.Spring:
                        Console.WriteLine("March to May");
                        break;
                    case Season.Summer:
                        Console.WriteLine("June to August");
                        break;
                    case Season.Autumn:
                        Console.WriteLine("September to November");
                        break;
                    case Season.Winter:
                        Console.WriteLine("December to February");
                        break;
                }
            }
            else
            {
                Console.WriteLine("Invalid season!");
            }
            #endregion

            #region 5
            Permissions userPermissions = Permissions.Read | Permissions.Write;

            Console.WriteLine($"Current Permissions: {userPermissions}");

            // Add Execute
            userPermissions |= Permissions.Execute;

            // Remove Write
            userPermissions &= ~Permissions.Write;

            // Check if Delete 
            bool hasDelete = userPermissions.HasFlag(Permissions.Delete);

            Console.WriteLine($"Updated Permissions: {userPermissions}");
            Console.WriteLine($"Has Delete Permission? {hasDelete}");
            #endregion

            #region 6
            Console.Write("Enter a color: ");
            string input = Console.ReadLine();
            Color color;

            if (Enum.TryParse(input, true, out color))
            {
                Console.WriteLine($"{color} is a primary color.");
            }
            else
            {
                Console.WriteLine($"{input} is not a primary color.");
            }
            #endregion

            #region 7
            point x1, y1;
            Console.WriteLine("Enter first point:");
            Console.Write("X1: ");
            int.TryParse(Console.ReadLine(), out int x);
            Console.WriteLine("Enter second point:");
            Console.Write("X2: ");
            int.TryParse(Console.ReadLine(), out int y);
            double distance = Math.Sqrt(Math.Pow(x - x, 2) + Math.Pow(y - y, 2));
            Console.WriteLine($"dis{distance}");
            #endregion

            #region 8
            Person[] people1 = new Person[3];

            for (int i = 0; i < 3; i++)
            {
                Console.Write($"Enter name of person {i + 1}: ");
                people[i].Name = Console.ReadLine();

                Console.Write($"Enter age of person {i + 1}: ");
                people[i].Age = Convert.ToInt32(Console.ReadLine());
            }

            Person oldest = people[0];
            for (int i = 1; i < people.Length; i++)
            {
                if (people[i].Age > oldest.Age)
                {
                    oldest = people[i];
                }
            }

            Console.WriteLine($"The oldest person is {oldest.Name}, Age: {oldest.Age}");
        }
        #endregion


    }
    
}
