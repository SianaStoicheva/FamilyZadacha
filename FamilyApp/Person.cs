using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace FamilyApp
{
    public class Person
    {
        private string name;
        private string role;
        private int age;

        public string Name
        {
            get
            {
                return name;
            }
            set
            {
                name = value;
            }        
        }
        public string Role
        {
            get
            {
                return role;
            }
            set
            {
                role = value;
            }
        }
        public int Age
        {
            get
            {
                return age;
            }
            set
            {
                age = value;
            }
        }
        public Person (string name, string role, int age)
        {
            this.Name = name;
            this.Role = role;
            this.Age = age;
        }

        public override string ToString()
        {
            return $"Name: {name}, Role: {role}, Age: {age}";
        }
    }
}
