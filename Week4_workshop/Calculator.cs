using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week4_workshop
{
    public class Calculator
    {
        // void method
        public void PrintWelcome()
        {
            Console.WriteLine("\n===Welcome to the calculator===");
        }

        // return type method
        public int Add(int num1, int num2)
        {
            return num1 + num2;
        }

        public int Multiply(int num1, int num2 = 1)
        {
            return num1 * num2;
        }
    }
}
