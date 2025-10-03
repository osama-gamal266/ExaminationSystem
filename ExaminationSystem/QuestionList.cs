using System.Collections.Generic;
using System.IO;

namespace ExaminationSystem

{
    public class QuestionList : List<Question>
    {
        private readonly string _logFile;

        public QuestionList(string fileName)
        {
            _logFile = $"{fileName}.txt";
        }

        public new void Add(Question question)
        {
            base.Add(question);

            using (StreamWriter writer = new StreamWriter(_logFile, true))
            {
                writer.WriteLine(question.ToString());
            }
        }
    }
}
