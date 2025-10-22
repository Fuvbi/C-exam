namespace C_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Subject subject = new Subject(101, "Programming Fundamentals");

            Final_Exam? exam = new Final_Exam(30, 2);

            Answer[] tfAnswers = {
            new Answer(1, "True"),
            new Answer(2, "False")
        };

            Answer[] mcqAnswers = {
            new Answer(1, "Python"),
            new Answer(2, "C#"),
            new Answer(3, "Java")
        };

            TrueFalseQuestion q1 = new TrueFalseQuestion("Q1:", "C# is a programming language ", 5, tfAnswers, tfAnswers[0]);

            MCQQuestion q2 = new MCQQuestion("Q2:", "Which language is used  ASP.NET?", 5, mcqAnswers, mcqAnswers[1]);


            exam.Questions[0] = q1;
            exam.Questions[1] = q2;
            subject.CreateExam(exam);
            Console.WriteLine(subject);
            subject.EXam = exam;
            exam.ShowExam();

        }
    }
}
