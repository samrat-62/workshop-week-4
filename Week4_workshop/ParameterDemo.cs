using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week4_workshop
{
    public class ParameterDemo
    {
        // increase method
        public void Increase(ref int number)
        {
            number = number + 10;
        }

        // fullname out parameter
        public void GetFullName(out string fullName)
        {
            fullName = "Samrat Jung Katuwal";
        }

        // params method
        public int SumAll(params int[] numbers)
        {
            int sum = 0;

            foreach(int num in numbers)
            {
                sum = sum + num;
            }
            return sum;
        }
    }
}
