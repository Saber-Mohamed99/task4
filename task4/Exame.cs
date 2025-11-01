using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task4
{
    internal class Exame 
    {
  
        public int grade { get; set ; } = 0;
        public int markofexame { get; set; }= 0;
        public List<Question> ReceivedItems { get; set; }

        public void ShowExame(QuestionList questions)
        {
            ReceivedItems = questions.Questions;
            foreach (var item in ReceivedItems)
            {
                item.Display();
                     string answer=Console.ReadLine();
                    if (answer.Trim().ToLower() == item.Answer.Trim().ToLower())
                    {
                        grade += item.Mark;
                    }
                    markofexame += item.Mark;
            }
        }
    }
}
