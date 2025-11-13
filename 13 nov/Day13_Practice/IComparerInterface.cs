using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day13_Practice
{
    public class ProductInfo
    {
        public int productId {  get; set; }
        public string productName { get; set; }
        public decimal price { get; set; }
        public double rating {  get; set; }
    }
   
    public class SortByPriceAscending : IComparer<ProductInfo>
    {
        public int Compare(ProductInfo x, ProductInfo y)
        {
            return x.price.CompareTo(y.price);
        }

        
    }
    public class SortByPriceDescending:IComparer<ProductInfo>
    {
        

        public int Compare(ProductInfo x,ProductInfo y)
        {
            return y.price.CompareTo(x.price);
        }
    }

    public class SortByName : IComparer<ProductInfo>
    {
        public int Compare(ProductInfo x, ProductInfo y)
        {
            return x.productName.CompareTo(y.productName);
        }
    }

    public class SortByRating:IComparer<ProductInfo>
    {
        public int Compare(ProductInfo x,ProductInfo y)
        {
            return x.rating.CompareTo(y.rating);
        }
    }
    internal class IComparerInterface
    {
        static void Main(string[] args)
        {
            List<ProductInfo> list = new List<ProductInfo>()
            {
                new ProductInfo {productId=1,productName="Laptop",price=23000,rating=4},
                new ProductInfo {productId=2,productName="Mouse",price=2300,rating=4.5},
                new ProductInfo {productId=3,productName="charger",price=2100,rating=5},
                new ProductInfo {productId=4,productName="monitor",price=12000,rating=3},
                new ProductInfo {productId=5,productName="CPU",price=2400,rating=5}

            };
            Console.WriteLine("1. sort by Price ");
            list.Sort(new SortByPriceAscending());
            DisplayProducts(list);

            Console.WriteLine("\n2. sort by Price as descending");
            list.Sort(new SortByPriceDescending());
            DisplayProducts(list);

            Console.WriteLine("\n3. Sort by Name");
            list.Sort(new SortByName());
            DisplayProducts(list);

            Console.WriteLine("\n4. Sort by Rating");
            list.Sort(new SortByRating());
            DisplayProducts(list);
        }
        static void DisplayProducts(List<ProductInfo> products)
        {
            foreach (var Product in products)
            {
                Console.WriteLine($"productid :{Product.productId},productName :{Product.productName},price : {Product.price},rating : {Product.rating}");
            }
        }
    }
}
