using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace GOFPattern
{
    public class LegacyPrinter
    {
        public void OldPrint(string text)
        {
            Console.WriteLine($"Legacy Printer printing (old way): {text}");
        }
    }

    public interface IPrinter
    {
        void Print(string text);
    }

    // Modern Printer (already matches interface)
    public class ModernPrinter : IPrinter
    {
        public void Print(string text)
        {
            Console.WriteLine($"Modern Printer printing: {text}");
        }
    }
    public class LegacyPrinterAdapter : IPrinter
    {
        private readonly LegacyPrinter legacyPrinter;// null

        public LegacyPrinterAdapter(LegacyPrinter legacyPrinter)
        {
            this.legacyPrinter = legacyPrinter;
        }

        public void Print(string text)
        {
            // Adapter translates Print() to OldPrint()
            legacyPrinter.OldPrint(text);
        }
    }
    internal class adaptor_pattern
    {
        
        static void Main(string[] args)
        {
            IPrinter p = new ModernPrinter();
            p.Print("hello world");

            LegacyPrinter o = new LegacyPrinter();
            IPrinter p2 = new LegacyPrinterAdapter(o);
            p2.Print("good afternoon");// calls the older printer

        }
    }
}
