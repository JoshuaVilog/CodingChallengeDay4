using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingChallenge4
{
    class Program
    {
        static void CountNumbers(int[] numbers)
        {
            int countPositive = 0;
            int countNegative = 0;

            for(int index = 0; index < numbers.Length; index++)
            {
                if(numbers[index] > 0)
                {
                    countPositive++;
                } else if(numbers[index] < 0)
                {
                    countNegative++;
                }
            }

            Console.WriteLine("Positive: " + countPositive + "\n Negative: " + countNegative);
        }
        static void Main(string[] args)
        {
            CountNumbers(new int[] { -1, -5, -10 });

            Console.ReadKey();
        }

        /*
         Nung nakita ko agad yung tanong, alam kong basic na agad para saken.

         */
    }
}
