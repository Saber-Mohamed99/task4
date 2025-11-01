using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task4
{
    internal class MultibleChoice :Question
    {
        public string[] Choices { get; set; }


        public MultibleChoice(int type, string level, string question, int mark, string answer, string[] choices)
              : base(type, level, question, mark, answer)
        {
            Choices = choices;
        }
        public override void Display()
        {
            Console.WriteLine("Type of question :Multible choice");
            Console.WriteLine($"Question :{question}");
            for (int i = 0; i < Choices.Length; i++)
            {
                Console.WriteLine($"Choice{i+1} :{Choices[i]}");
            }
            Console.Write("Enter your answers: ");

        }
    }
}
