using System;

namespace ExaminationSystem
{
    public class TrueFalseQuestion : Question
    {
        public override string Header => "True/False Question";

        public TrueFalseQuestion()
        {
            AnswerList = new Answer[2];
            AnswerList[0] = new Answer(1, "True");
            AnswerList[1] = new Answer(2, "False");
        }

        public override void AddQuestion()
        {
            Console.WriteLine(Header);
            Console.WriteLine("Enter Question Body:");
            Body = Console.ReadLine();

            int mark;
            do
            {
                Console.WriteLine("Enter Marks:");
            } while (!int.TryParse(Console.ReadLine(), out mark) || mark < 1);
            Marks = mark;

            int rightAnswerId;
            do
            {
                Console.WriteLine("Enter Correct Answer Id (1 for True, 2 for False):");
            } while (!int.TryParse(Console.ReadLine(), out rightAnswerId) || rightAnswerId < 1 || rightAnswerId > 2);

            RightAnswer = AnswerList[rightAnswerId - 1];
        }
    }
}
