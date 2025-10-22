using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_2
{
    abstract class Exam
    {
        public int Time
        {
            get; set;
        }

        public int NumberOfQuestions { get; set; }
          
        public Question[]? Questions { get; set; }


        public Exam(int time , int numberOfQuestions)
        {
            Time = time;
            NumberOfQuestions = numberOfQuestions;
            Questions = new Question[NumberOfQuestions];
        }

        public abstract void ShowExam();

    }


    internal class Final_Exam : Exam
    {
        public Final_Exam(int time, int numberOfQuestions) : base(time, numberOfQuestions)
        {
        }

        public override void ShowExam()
        {

            int totemark = 0;
            Console.WriteLine("Final Exam:\n");

            for (int i = 0; Questions?.Length > i; i++)
            {
                Question q = Questions[i];

                Console.WriteLine($"{q.Header} {q.Body}");
                Console.WriteLine("Answers:");

                for(int j = 0;q.Answers?.Length > j; j++)
                {
                    Answer answer = q.Answers[j];
                    Console.WriteLine($"{answer.AnswerId}. {answer.AnswerText}");

                }
                Console.Write("Enter answer id: ");

                int.TryParse(Console.ReadLine(), out int value);
 
                for( int j = 0;j <q.Answers?.Length ; j++)
                {
                    if (q.Answers[j].AnswerId == value)
                    {
                        totemark += q.Mark;
                    }
                }



            }

            Console.WriteLine($"Correct , marks {totemark}");




        }
    }




    internal class Practical_Exam : Exam
    {
        public Practical_Exam(int time, int numberOfQuestions) : base(time, numberOfQuestions)
        {
        }

        public override void ShowExam()
        {
            Console.WriteLine("=== Practical_Exam  ===");

            Answer? inputs = null;
            foreach (Question Q in Questions) 
            {

                Q.Display();

                Console.WriteLine(" Enter the answer : ");
                
                int.TryParse(Console.ReadLine(), out int value);

                for (int i = 0; Q.Answers?.Length > i; i++)
                {

                    if (Q.Answers[i].AnswerId == value) 
                    { 
                        inputs = Q.Answers[i];
                        break;
                    }

                }
                if (inputs != null)
                {
                    Console.WriteLine("Correct!");

                }
                else
                {
                    Console.WriteLine("Wrong! Answer");
                    Console.WriteLine($"answer is: {Q?.CorrectAnswer?.AnswerText}");
                }
            }

        }
    }
}
