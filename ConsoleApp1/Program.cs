using OOP_03;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee[] EmpArr = new Employee[3];

            EmpArr[0] = new Employee(1, "Ahmed", "M", 5000, new HireDate(10, 5, 2020), SecurityLevel.DBA);
            EmpArr[1] = new Employee(2, "Sara", "F", 3000, new HireDate(5, 3, 2022), SecurityLevel.guest);
            EmpArr[2] = new Employee(3, "Omar", "M", 7000, new HireDate(1, 1, 2019), SecurityLevel.Developer);





            Array.Sort(EmpArr, (e1, e2) =>
            {
                DateTime d1 = new DateTime(e1.HireDate.Year, e1.HireDate.Month, e1.HireDate.Day);
                DateTime d2 = new DateTime(e2.HireDate.Year, e2.HireDate.Month, e2.HireDate.Day);
                return d1.CompareTo(d2);
            });

            foreach (var emp in EmpArr)
            {
                Console.WriteLine(emp);
            }
        }
    }
}
