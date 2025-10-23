using System;

namespace FamilyApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter the family's last name: ");
            string familyName = Console.ReadLine();

            Family family = new Family(familyName);

            Console.Write("How many members does the family have? ");
            int count = int.Parse(Console.ReadLine());

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"Enter member details: {i + 1}:");

                Console.Write("Name: ");
                string name = Console.ReadLine();


                Console.Write("Role: ");
                string role = Console.ReadLine();

                Console.Write("Age: ");
                int age = int.Parse(Console.ReadLine());


                family.AddMember(new Person(name,role,age));
            }

            family.PrintFamilyInfo();
        }
    }
}

