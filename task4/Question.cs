using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task4
{
    internal abstract class  Question
    {
        public Question(int type, string level, string question, int mark, string answer)
        {
            Type = type;
            Level = level;
            this.question = question;
            Mark = mark;
            Answer = answer;
      

        }

        public int Type { get; set; }
        public string Level { get; set; }
        public string question { get; set; }
        public int Mark { get; set; }
        public string Answer { get; set; }


        public abstract void Display();
        
    }
 
}
