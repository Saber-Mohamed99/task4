namespace task4
{
    internal class Program
    {
        static void Main(string[] args)
        { 
            bool flage = false;
            QuestionList questionList = new QuestionList();
            while (true)
            {
                Console.WriteLine("1_Teacher mode\n" +
                    "2_Student mode\n" +
                    "3_exit");
                int mode = int.Parse(Console.ReadLine());
              
                if (mode == 1)
                {
                    flage = true;
                    questionList.Start();
                }
                else if (mode == 2 )
                {
                    if(flage == true)
                    {
                    Exame exame = new Exame();
                    Console.WriteLine("==============StartExame===========");
                    Console.WriteLine($"Time of the exame: {DateTime.Now}\n" +
                        $"Numbers of question: {questionList.Questions.Count()}");
                    exame.ShowExame(questionList);
                    Console.WriteLine($"Your grade is {exame.grade} from {exame.markofexame}");
                    }
                    else
                    {
                      Console.WriteLine("No exam available!");
                        continue;
                    }
                    
                }
                else
                {
                  
                    break;
                }
            }
                
        }
    }
}
