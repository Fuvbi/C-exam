using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_2
{
    internal class Answer : ICloneable, IComparable<Answer>
    {
        public int AnswerId { get; set; }
        public string? AnswerText { get; set; }

        public Answer(int id, string text)
        {
            AnswerId = id;
            AnswerText = text;
        }

        public override string ToString()
        {
            return $"{AnswerId} . {AnswerText}";
        }

        public int CompareTo(Answer? other)
        {
            return AnswerId.CompareTo(other?.AnswerId ?? 0);
        }

        public object Clone()
        {
            return new Answer(AnswerId, AnswerText ?? string.Empty);
        }
    }





}
