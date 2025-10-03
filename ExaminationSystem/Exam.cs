using System;
using System.Collections.Generic;

namespace ExaminationSystem
{
    public enum ExamMode { Starting, Queued, Finished }

    public abstract class Exam : ICloneable, IComparable<Exam>
    {
        public int Time { get; set; }
        public int NumberOfQuestions { get; set; }
        public Dictionary<Question, Answer> QuestionAnswerDict { get; set; }
        public ExamMode Mode { get; set; }
        public Subject ExamSubject { get; set; }

        protected Exam(int time, int numberOfQuestions, Subject subject)
        {
            Time = time;
            NumberOfQuestions = numberOfQuestions;
            QuestionAnswerDict = new Dictionary<Question, Answer>();
            ExamSubject = subject;
            Mode = ExamMode.Queued;
        }

        public abstract void ShowExam();

        public object Clone()
        {
            return this.MemberwiseClone();
        }

        public int CompareTo(Exam other)
        {
            return NumberOfQuestions.CompareTo(other.NumberOfQuestions);
        }

        public override string ToString()
        {
            return $"{ExamSubject.Name} Exam - Time: {Time}, Questions: {NumberOfQuestions}, Mode: {Mode}";
        }

        public override bool Equals(object obj)
        {
            if (obj is Exam exam)
                return Time == exam.Time && NumberOfQuestions == exam.NumberOfQuestions;
            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Time, NumberOfQuestions);
        }
    }
}
