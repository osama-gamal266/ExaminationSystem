namespace ExaminationSystem
{
    abstract class Question
    {
       public abstract string Header { get; } 
       public string Body {  get; }
       public int Marks {  get; }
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
            return $"{Header}\t Marks {Marks}\n------------\n{Body}\n";
        }
    }
    
}
