using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExceptionHandlingExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Exceptions Handling
            /* try{
                Block of code that may cause exception
            }
            catch{
             --error handling code
            }
            finally{
                Always Executes (optional)
            }*/

            try
            {
                Console.WriteLine("Enter int value a:");
                int a = int.Parse(Console.ReadLine());
                Console.WriteLine("Enter int value b:");

                int b = int.Parse(Console.ReadLine());
                int result = a / b;
                Console.WriteLine(result);
            }
            //try block expects catch block or it will throw error
            catch(Exception ex)// This (Exception ex) is parent class of all exception--it will always mention at last
            {
                Console.WriteLine(ex.StackTrace);
                Console.WriteLine(ex.Message);
                Console.WriteLine(ex.Source);
                Console.WriteLine(ex.GetType());


            }
            finally
            {
                Console.WriteLine("Execution completes"); 
            }
            
        }
    }
}
