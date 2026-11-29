using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace qwiz
{
    internal class Question : GameObject
    {
        Answer_question_block[] Answers;
        string Text;
    }
    public Question(Point position, int Width, int Height) : base(position, Width, Height)
        {
            
        }
    }
