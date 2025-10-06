using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Activity_3._6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // DSA Activity 3.6 - [Diaz, Vincent Jernee]

            int[] scores = new int[10];
            int sum = 0;

            Console.WriteLine("Enter 10 Scores 1 to 5: ");
            for (int i = 0; i < 10; i++)
            {
                Console.Write("Enter score " + (i + 1) + ": ");
                scores[i] = Convert.ToInt32(Console.ReadLine());
                sum += scores[i];
            }

            Console.Write("\nScores: ");
            for (int i = 0; i < 10; i++)
            {
                Console.Write(scores[i] + " ");
            }

            int average = sum / 10;
            Console.WriteLine("\nAverage score is " + average);

            if (average == 1)
                Console.WriteLine("Remark: Poor");
            else if (average == 2)
                Console.WriteLine("Remark: Fair");
            else if (average == 3)
                Console.WriteLine("Remark: Good");
            else if (average == 4)
                Console.WriteLine("Remark: Very Good");
            else if (average == 5)
                Console.WriteLine("Remark: Excellent");
            else
                Console.WriteLine("Remark: Invalid");

            Console.ReadKey();
        }
    }
}   