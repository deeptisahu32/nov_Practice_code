using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections;
using System.Runtime.Remoting.Services;

namespace Day10_Collection
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Department { get; set; }
        public decimal Salary { get; set; }
    }
    internal class ArrayListWithComplexType
    {
        static void Main(string[] args)
        {
            Employee employee = new Employee();

            // user define
            //Console.WriteLine("Enter Employee Id,name,Dept,Salary :");
            //employee.Id = Convert.ToInt32(Console.ReadLine());
            //employee.Name = Console.ReadLine();
            //employee.Department = Console.ReadLine();
            //employee.Salary=Convert.ToDecimal(Console.ReadLine());

            ArrayList employeeList = new ArrayList();
            employeeList.Add(new Employee { Id = 1,Name= "Deepa", Department="HR" ,Salary=34000m});
            employeeList.Add(new Employee { Id = 2, Name = "Ankita", Department = "Manager", Salary = 38000m });
            employeeList.Add(new Employee { Id = 3, Name = "Suresh", Department = "ITSG", Salary = 89000m });
            employeeList.Add(new Employee { Id = 4, Name = "Ram", Department = "Admin", Salary = 23000m });

            while (true)
            {
                Console.WriteLine("\nEmployee Prtal : ");
                Console.WriteLine("1. Add New Employee");
                Console.WriteLine("2. Display All Employee");
                Console.WriteLine("3. Search by Id");
                Console.WriteLine("4. Remove Employee");
                Console.WriteLine("5. Sort by Employee Salary");
                Console.WriteLine("6. Reverse Employee List");
                Console.WriteLine("7. Exit");

                Console.WriteLine("\nEnter your Choice");
                int Choice=Convert.ToInt32(Console.ReadLine());

                switch(Choice)
                {
                    case 1:
                        Console.WriteLine("\nEnter Employee details => Id,Name,Department,Salary for Adding New Employee");
                        employee.Id = Convert.ToInt32(Console.ReadLine());
                        employee.Name = Console.ReadLine();
                        employee.Department = Console.ReadLine();
                        employee.Salary = Convert.ToDecimal(Console.ReadLine());
                        employeeList.Add(employee);
                        break;
                    case 2:
                        Console.WriteLine("\nDisplaying All Employee Deatils");
                        foreach(Employee emp in employeeList)
                        {
                            Console.WriteLine($"Id:{emp.Id},Name:{emp.Name},Department:{emp.Department},Salary:{emp.Salary}");
                        }
                        break;
                    case 3:
                        Console.WriteLine("\nenter employee id for search employee details");
                        int SearchId=Convert.ToInt32(Console.ReadLine());
                        Employee foundEmp = null;
                        foreach(Employee emp in employeeList)
                        {
                            if( emp.Id == SearchId)
                            {
                                foundEmp= emp;
                                break;
                            }
                        }
                        if( foundEmp != null )
                        {
                            Console.WriteLine($"Found Employee : Id :{foundEmp.Id},Name:{foundEmp.Name},Department:{foundEmp.Department},Salary:{foundEmp.Salary}");
                        }
                        else
                        {
                            Console.WriteLine($"Employee not Found");
                        }
                        break;
                    case 4:
                        Console.WriteLine("\nEnter Employee id for remove employe details");
                        int removeid=Convert.ToInt32(Console.ReadLine());
                        Employee empToRemove = null;
                        foreach( Employee emp in employeeList)
                        {
                            if(emp.Id == removeid)
                            {
                                empToRemove= emp;
                                break;
                            }                            
                        }
                        if( empToRemove != null )
                        {
                            employeeList.Remove( empToRemove );
                            Console.WriteLine("Removed Employee Successfully");
                        }
                        break;
                    case 5:
                        Console.WriteLine("\nsort by employee salary");
                        employeeList.Sort(new SalaryComparer());
                        Console.WriteLine("Employee sorted by salary");
                        foreach( Employee emp in employeeList)
                        {
                            Console.WriteLine($"Id:{emp.Id},Name:{emp.Name},Department:{emp.Department},Salary:{emp.Salary}");

                        }
                        break;
                    case 6:
                        Console.WriteLine($"\nReverse employee list");
                        employeeList.Reverse();
                        Console.WriteLine("Employee list in reverse order");
                        foreach ( Employee emp in employeeList)
                        {
                            Console.WriteLine($"Id:{emp.Id},Name:{emp.Name},Department:{emp.Department},Salary:{emp.Salary}");

                        }
                        break;
                    case 7:
                        Console.WriteLine("\nfor exit");
                        Environment.Exit(0);
                        break;
                    default:
                        Console.WriteLine("Invalid Case number , please Enter between 1 to 6");
                        break;

                }
                Console.ReadLine();
            }

        }
        public class SalaryComparer : IComparer
        {
            public int Compare(object x, object y)
            {
                return ((Employee)x).Salary.CompareTo( ((Employee)y).Salary);
            }
        }
    }
}
