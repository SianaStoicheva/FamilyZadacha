using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace FamilyApp
{
    public class Family
    {
        private string familyName;
        private List<Person> familyMembers;

        public string FamilyName
        {
            get
            {
                return familyName;
            }
            set
            {
                familyName = value;
            }
        }

        public List<Person> FamilyMembers
        {
            get
            {
                return familyMembers;
            }
            private set
            {
                familyMembers = value;
            }
        }

        public Family(string familyName)
        {
            this.FamilyName = familyName;
            this.FamilyMembers = new List<Person>();
        }
        public void AddMember(Person familymembers)
        {
            FamilyMembers.Add(familymembers);
        }
        public Person GetOldestMember()
        {
            return FamilyMembers.OrderByDescending(p => p.Age).First();
        }
        public void PrintFamilyInfo()
        {
            Console.WriteLine($"Family: {FamilyName}");
            Console.WriteLine($"Number of members: {FamilyMembers.Count}");
            Console.WriteLine("Members: ");
            foreach (var familymember in FamilyMembers)
            {
               Console.WriteLine($"Name: {familymember.Name}, Role: {familymember.Role}, Age: {familymember.Age}");
            }
            Person oldest = GetOldestMember();
            if (oldest != null)
            {
                Console.WriteLine($"The oldest is: {oldest.Name}, {oldest.Age} г., {oldest.Role}");
            }
            else
            {
                Console.WriteLine("No members added.");
            }
        }
    }
}
