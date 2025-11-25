using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UsingSrp
{

    public abstract class Database
    {
        public abstract void Save();
    }
    public class SqlDatabase : Database
    {
        public override void Save()
        {
            Console.WriteLine("Saving to SQL Database");
        }
    }
    public class OrderProcessor
    {
        private readonly Database database;
        public OrderProcessor(Database database)
        {
            this.database = database;
        }
        public void Process()
        {
            database.Save();
        }
    }
    internal class DIP
    {
        public static void Main(string[] args)
        {
            Database database = new SqlDatabase();
            OrderProcessor processor = new OrderProcessor(database);

            processor.Process();

            Console.ReadLine();
        }        
    }
}