using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prelim_Exam_Odd_Numbers_Between_1_50_BSIT2B
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Odd numbers from 1 to 50: ");

            for (int i = 0; i <= 50; i++)
            {
                if (i % 2 != 0)
                    Console.WriteLine(i);
            }
        }
    }
}
