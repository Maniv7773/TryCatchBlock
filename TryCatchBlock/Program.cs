using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TryCatchBlock
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Enter a number to divide 100 by:");
                int a = int.Parse(Console.ReadLine());
                Console.WriteLine("Enter another number to divide 100 by:");
                int b = int.Parse(Console.ReadLine());
                if (b == 0)
                {
                    Console.WriteLine("Division by zero is not allowed.");
                    Console.WriteLine("Enter a number to divide 100 by:");
                    b = int.Parse(Console.ReadLine());
                }
                
                int div = a / b;
                Console.WriteLine("100 divided by {0} and {1} is: {2}", a, b, div);
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine("Error : invalid Because u divided by zero");
            }
            catch (FormatException ex)
            {
                Console.WriteLine("Error: Invalid input format. Please enter valid integers.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred. Please ensure you are not dividing by zero and that you entered valid numbers.");
            }
            finally
            {
                Console.WriteLine("Execution completed. Press any key to exit.");
                Console.ReadKey();
            }


        }
    }
}
