using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task4
{
    internal class TrueOrFalse :Question
    {
        public TrueOrFalse(int type,string level,string question, int mark, string answer)
            : base(type,level, question, mark, answer) { }
        public override void Display()
        { 
                Console.WriteLine("Type of question :true or false");
                Console.WriteLine($"Question: {question}");
              Console.Write("Enter your answer true or false: ");
        }
    }
}
