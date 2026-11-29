using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace qwiz
{
    public interface IQuestion
    {
        string Text { get; }
        IReadOnlyList<string> Answers { get; }
        bool IsCorrect { get; }
        int Time { get; }

    }
}
