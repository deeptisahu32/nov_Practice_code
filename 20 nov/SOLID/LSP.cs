using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UsingSrp
{

    public abstract class EmployeeBase
    {
        public int EmpId { get; set; }
        public string EmpName { get; set; }
        public string EmpDept { get; set; }
    }

    public interface IBonusEligible
    {
        decimal GetBonus(decimal salary);
    }

    internal class LSP
    {

        public class PermanentEmployee : EmployeeBase, IBonusEligible
        {
            public decimal GetBonus(decimal salary)
            {
                return salary * 0.20m; 
            }
        }

        public class ContractEmployee : EmployeeBase
        {

        }

        public static void Main(string[] args)
        {
            IBonusEligible permanentEmp = new PermanentEmployee();

            Console.WriteLine($"Permanent Employee Bonus: {permanentEmp.GetBonus(50000)}");

            ContractEmployee contractEmp = new ContractEmployee();
            Console.WriteLine($"Contract Employee: No bonus applicable");

            Console.ReadLine();

        }
    }
}
