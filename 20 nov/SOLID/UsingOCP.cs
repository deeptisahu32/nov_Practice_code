using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UsingSrp
{
    internal class UsingOCP
    {

      public static void Main(string[] args)
      {
            DiscountService vipService = new DiscountService(new VipDiscount());
            Console.WriteLine($"VIP Discount: {vipService.ApplyDiscount()}");

           
            DiscountService employeeService = new DiscountService(new EmployeeDiscount());
            Console.WriteLine($"Employee Discount: {employeeService.ApplyDiscount()}");

            
            DiscountService regularService = new DiscountService(new NoDiscount());
            Console.WriteLine($"Regular Discount: {regularService.ApplyDiscount()}");
            Console.ReadLine();
      }


        public interface IDiscountStrategy
        {
            decimal ApplyDiscount();
        }
        public class VipDiscount : IDiscountStrategy
        {
            public decimal ApplyDiscount() => 0.8m; // 20% discount
        }

        public class EmployeeDiscount : IDiscountStrategy
        {
            public decimal ApplyDiscount() => 0.5m; // 50% discount
        }

        public class NoDiscount : IDiscountStrategy
        {
            public decimal ApplyDiscount() => 0m; // No discount
        }

        public class DiscountService
        {
            private readonly IDiscountStrategy _discountStrategy;

            public DiscountService(IDiscountStrategy discountStrategy)
            {
                _discountStrategy = discountStrategy;
            }

            public decimal ApplyDiscount()
            {
                return _discountStrategy.ApplyDiscount();
            }
        }
    }
}
