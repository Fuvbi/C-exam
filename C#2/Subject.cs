using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_2
{
    internal class Subject
    {
        public int SubjectId { get; set; }
        public string? SubjectName { get; set; }
        public Exam? EXam { get; set; }


        public Subject(int id, string name)
        {
            SubjectId = id;
            SubjectName = name;
        }


        public void CreateExam(Exam exam1)
        {
            Exam exam = exam1;
        }

        public override string ToString()
        {
            return $"Subject: {SubjectName} (ID: {SubjectId})";
        }
    }
}
