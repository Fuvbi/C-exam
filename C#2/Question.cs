using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace C_2
{
    abstract class Question :ICloneable
    {
        public string? Header { get; set; }
        public string? Body { get; set; }

        public int Mark {  get; set; }

        public Answer[]? Answers { get; set; }

        public Answer? CorrectAnswer {  get; set; }


        public Question(string? header, string? body, int mark, Answer[]? answers, Answer? correctAnswer)
        {
            Header = header;
            Body = body;
            Mark = mark;
            Answers = answers;
            CorrectAnswer = correctAnswer;
        }


        public abstract void Display();


        public override string ToString()
        {
            return $"{Header}\n{Body}\nMark: {Mark}";
        }

        public object Clone()
        {
            if (Answers == null)
                return new Answer[0];

          
            Answer[] clonedAnswers = (Answer[]) Answers.Clone();

            return clonedAnswers;

        }
    }




    internal class MCQQuestion : Question
    {
        public MCQQuestion(string? header, string? body, int mark, Answer[]? answers, Answer? correctAnswer) :
            base(header, body, mark, answers, correctAnswer)
        { }
        
        public override void Display()
        {
            Console.WriteLine($"{Header}\n{Body}");

            if (Answers != null)
            {
                foreach(Answer ans in Answers)
                {
                    Console.WriteLine(ans);
                }
            }


        }
    }



    internal class TrueFalseQuestion : Question
    {
        public TrueFalseQuestion(string? header, string? body, int mark, Answer[]? answers, Answer? correctAnswer) 
            : base(header, body, mark, answers, correctAnswer) { }
       

        public override void Display()
        {
            Console.WriteLine($"{Body}: (True / False)\n");

            Console.WriteLine($"{Header}\n");
            if (Answers != null)
            {
                foreach (Answer ans in Answers)
                    Console.WriteLine(ans);
            }

        }
    }




}
