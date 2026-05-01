using System;
using System.Collections.Generic;

namespace GenerateSequenceQueue
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Queue<int> sequence = new Queue<int>();

            Console.Write("Enter N: ");
            int n = int.Parse(Console.ReadLine());

            Console.Write("How many sequence numbers should be printed? ");
            int count = int.Parse(Console.ReadLine());

            sequence.Enqueue(n);

            Console.WriteLine("Sequence:");

            for (int i = 0; i < count; i++)
            {
                int currentNumber = sequence.Dequeue();

                Console.Write(currentNumber + " ");

                sequence.Enqueue(currentNumber + 1);
                sequence.Enqueue(2 * currentNumber + 1);
                sequence.Enqueue(currentNumber + 2);
            }
        }
    }
}