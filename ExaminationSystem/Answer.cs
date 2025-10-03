namespace ExaminationSystem
{
    public class Answer
    {
        public int AnswerId { get; set; }
        public string AnswerText { get; set; }

        public Answer() { }

        public Answer(int answerId, string answerText)
        {
            AnswerId = answerId;
            AnswerText = answerText;
        }

        public override string ToString()
        {
            return $"{AnswerId}. {AnswerText}";
        }

        public override bool Equals(object obj)
        {
            if (obj is Answer other)
                return AnswerId == other.AnswerId && AnswerText == other.AnswerText;
            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(AnswerId, AnswerText);
        }
    }
}
