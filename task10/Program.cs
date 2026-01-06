using System;
using System.Collections;

namespace EmployeeApp
{
    public class Employee
    {
        public string EmployeeName { get; set; }
        public int EmployeeID { get; set; }
        public double Salary { get; set; }

        public Employee(string name, int id, double salary)
        {
            EmployeeName = name;
            EmployeeID = id;
            Salary = salary;
        }
    }
    public class EmployeeDAl
    {
        private ArrayList employees = new ArrayList();
        public bool AddEmployee(Employee emp)
        {
            employees.Add(emp);
            return true;
        }
        public bool DeleteEmployee(int id)
        {
            foreach (Employee emp in employees)
            {
                if (emp.EmployeeID == id)
                {
                    employees.Remove(emp);
                    return true;
                }
            }
            return false;
        }
        public string searchEmployee(int id)
        {
            foreach (Employee emp in employees)
            {
                if (emp.EmployeeID == id)
                {
                    return emp.EmployeeName;
                }
            }
            return null;
        }
        public Employee[] getAllEmployeesList()
        {
            Employee[] empArray = new Employee[employees.Count];
            employees.CopyTo(empArray);
            return empArray;
        }
    }
    class program
    {
        static void Main(string[]args)
        {
            EmployeeDAl dal = new EmployeeDAl();

            dal.AddEmployee(new Employee("vimal", 101, 30000));
            dal.AddEmployee(new Employee("viswa", 202, 45000));
            dal.AddEmployee(new Employee("john", 103, 100000));
            string name = dal.searchEmployee(0);
            Console.WriteLine(name);

            dal.DeleteEmployee(102);

            Employee[] all = dal.getAllEmployeesList();
            foreach (var e in all)
            {
                Console.WriteLine(e.EmployeeID + "  " + e.EmployeeName + "  " + e.Salary);
            }
        }
    }
}


