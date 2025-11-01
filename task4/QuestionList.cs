using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task4
{
    internal class QuestionList
    {
        public QuestionList()
        {
            Questions =new List<Question>();
        }
      
        public List<Question> Questions { get; set; }

        public void Start()
        {
            Console.WriteLine("How many question you want");
            int number =int.Parse(Console.ReadLine());
            for (int i = 0; i < number; i++)
            {
                QetQuestion();
            }
            
        }

        public void QetQuestion()
        {

            Console.WriteLine("Type of question you want?\n" +
                "1_True or false question\n" +
                "2_Choose one question \n" +
                "3_Multible choice question\n" +
                "choose among numbers (1,2,3)");
            int type = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter the question level:");
            string level = Console.ReadLine();
            Console.WriteLine("Enter the question:");
            string question = Console.ReadLine();
            Console.WriteLine("Enter the question mark:");
            int mark = int.Parse(Console.ReadLine());
            string answer;
            Question Q;

            if (type == 1)
            {
                Console.WriteLine("Answer:");
                answer = Console.ReadLine();
                Q = new TrueOrFalse(type, level, question, mark, answer);
                Questions.Add(Q);
            }
            else
            {

                string[] choices = new string[4];
                for (int i = 0; i < 4; i++)
                {
                    Console.Write($"Enter the choice number {i+1}: ");
                    choices[i] = Console.ReadLine();
                }

                Console.WriteLine("Answer:");
                answer = Console.ReadLine();
                Q = new OneChoice(type, level, question, mark, answer, choices);
                Questions.Add(Q);
            
            }

        }
    }
}
