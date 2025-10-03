namespace ExaminationSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }
    class MCQQuestions : Question
    {
        public override string Header => throw new NotImplementedException();

        public override void AddQuestion()
        {
            throw new NotImplementedException();
        }
    }
}
