using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace qwiz
{
    public interface IQuestion
    {
        public interface IQuestion
        {
            string Kind { get; }
            string Text { get; }
            IReadOnlyList<string> Answers { get; }
            int CorrectIndex { get; }
            int Time { get; }
            bool IsCorrect(int answerIndex);
        }
    }
}
