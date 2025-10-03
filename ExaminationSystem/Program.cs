using System;
using System.Diagnostics;

namespace ExaminationSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Subject subject = new Subject(1, "C#");
            subject.CreateExam();

            Console.WriteLine("Do you want to start the exam? (y/n):");
            char c = Console.ReadKey().KeyChar;
            Console.WriteLine();

            if (c == 'y' || c == 'Y')
            {
                Console.Clear();
                Stopwatch sw = new Stopwatch();
                sw.Start();

                subject.SubjectExam.ShowExam();

                sw.Stop();
                Console.WriteLine($"Time Taken: {sw.Elapsed}");
            }
            else
            {
                Console.WriteLine("Exam Cancelled!");
            }
        }
    }
}
