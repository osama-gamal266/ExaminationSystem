using System;

namespace ExaminationSystem
{
    public class MCQQuestion : Question
    {
        public override string Header => "MCQ Question";

        public MCQQuestion()
        {
            AnswerList = new Answer[3];
        }

        public override void AddQuestion()
        {
            Console.WriteLine(Header);
            Console.WriteLine("Enter Question Body:");
            Body = Console.ReadLine();

            int mark;
            do
            {
                Console.WriteLine("Enter Question Marks:");
            } while (!int.TryParse(Console.ReadLine(), out mark) || mark < 1);
            Marks = mark;

            Console.WriteLine("Enter 3 Possible Answers:");
            for (int i = 0; i < 3; i++)
            {
                Console.Write($"Answer {i + 1}: ");
                AnswerList[i] = new Answer(i + 1, Console.ReadLine());
            }

            int rightAnswerId;
            do
            {
                Console.WriteLine("Enter Id of the Correct Answer:");
            } while (!int.TryParse(Console.ReadLine(), out rightAnswerId) || rightAnswerId < 1 || rightAnswerId > 3);

            RightAnswer = AnswerList[rightAnswerId - 1];
        }
    }
}
