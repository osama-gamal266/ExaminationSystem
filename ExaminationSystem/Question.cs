namespace ExaminationSystem
{
    public abstract class Question
    {
        public abstract string Header { get; }
        public string Body { get; set; }
        public int Marks { get; set; }
        public Answer[] AnswerList { get; set; }
        public Answer RightAnswer { get; set; }
        public Answer UserAnswer { get; set; }

        public Question()
        {
            RightAnswer = new Answer();
            UserAnswer = new Answer();
        }

        public abstract void AddQuestion();

        public override string ToString()
        {
            return $"{Header}\nMarks: {Marks}\n{Body}";
        }

        public override bool Equals(object obj)
        {
            if (obj is Question q)
                return Body == q.Body && Marks == q.Marks;
            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Body, Marks);
        }
    }
}
