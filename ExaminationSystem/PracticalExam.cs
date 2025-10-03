using System;

namespace ExaminationSystem
{
    public class PracticalExam : Exam
    {
        public PracticalExam(int time, int numberOfQuestions, Subject subject)
            : base(time, numberOfQuestions, subject) { }

        public override void ShowExam()
        {
            Console.WriteLine("Practical Exam Started...");
            Mode = ExamMode.Starting;

            foreach (var q in QuestionAnswerDict.Keys)
            {
                Console.WriteLine(q.ToString());
                foreach (var ans in q.AnswerList)
                {
                    Console.WriteLine(ans);
                }
                Console.Write("Your Answer: ");
                int userChoice = int.Parse(Console.ReadLine());
                q.UserAnswer = q.AnswerList[userChoice - 1];

                Console.WriteLine($"Correct Answer: {q.RightAnswer.AnswerText}");
            }

            Mode = ExamMode.Finished;
        }
    }
}
