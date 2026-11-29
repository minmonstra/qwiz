using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace qwiz
{
    abstract class Base_Question:IQuestion
    {
        string Text { get;  }
        IReadOnlyList<string> Answers { get; }
        bool IsCorrect { get; }
        int Time { get; }
     
    }
    public Speed_Qiestion(string question, IReadOnlyList<string> answers, int rightAnswer,int time)
        {
            Text = question;
            Answers = answers;
            IsCorrect = rightAnswer == 1;  
            Time = time;

        }

        public StandardQuestion(string question, IReadOnlyList<string> answers, int rightAnswer, int time)
        {
            Text = question;
            Answers = answers;
            IsCorrect = rightAnswer == 1;
           

        }
    }
