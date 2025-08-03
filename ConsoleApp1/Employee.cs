using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_03
{
    internal class Employee
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public Gender Gender { get; set; }

        public double Salary { get; set; }
        public HireDate HireDate { get; set; }
        public SecurityLevel Security { get; set; }
        public Employee(int id, string name, string gender, double salary, HireDate hireDate, SecurityLevel security)
        {
            ID = id;
            Name = name;
            Gender = Gender;
            Salary = salary;
            HireDate = hireDate;
            Security = security;
        }

        public override string ToString()
        {
            return $"ID: {ID}, Name: {Name}, Gender: {Gender}, Salary: {string.Format("{0:C}", Salary)}, " +
                   $"Hire Date: {HireDate}, Security: {Security}";
        }

    }
}
