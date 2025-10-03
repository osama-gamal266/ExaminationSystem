using System;

namespace ExaminationSystem
{
    public class Subject
    {
        public int SubjectId { get; set; }
        public string Name { get; set; }
        public Exam SubjectExam { get; set; }

        public Subject(int id, string name)
        {
            SubjectId = id;
            Name = name;
        }

        public void CreateExam()
        {
            Console.WriteLine("Enter Exam Type (1 = Practical, 2 = Final):");
            int type = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter Exam Time (Minutes):");
            int time = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter Number of Questions:");
            int numQ = int.Parse(Console.ReadLine());

            if (type == 1)
                SubjectExam = new PracticalExam(time, numQ, this);
            else
                SubjectExam = new FinalExam(time, numQ, this);
        }
    }
}
