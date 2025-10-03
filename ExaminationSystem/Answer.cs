namespace ExaminationSystem
{
    class Answer
    {
        public int AnswerId { get; set; }
        public string AnswerText { get; set; }
        public Answer(){ }
        public Answer(int answerId, string answerTetx)
        {
            AnswerId = answerId;
            AnswerText = answerTetx;
        }
        public override string ToString()
        {
            return $"{AnswerId} - {AnswerText}"
            ;
        }
    }
}
