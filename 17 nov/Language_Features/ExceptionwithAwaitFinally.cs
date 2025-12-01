using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Language_Features
{
    public  class ExceptionwithAwaitFinally
    {
        
        static void Main(string[] args)
        {
            //simple
            /**
            try
            {
                throw new Exception("Minor");
            }
            catch(Exception ex) when(ex.Message=="minor")
            {
                Console.WriteLine("Handled minor exception");
            }
            catch(Exception ex)
            {
                Console.WriteLine("General exception");
            }
            **/

            async Task processAsync()
            {
                try
                {
                    throw new Exception("Test");
                }
                catch(Exception ex)
                {
                    await SaveLogAsync($"error:{ex.Message}");
                }
                finally
                {
                    await SaveLogAsync("Process completed");
                }
            }
        }
        private static async Task SaveLogAsync(string v)
        {
            throw new NotImplementedException();
        }
    }
}
