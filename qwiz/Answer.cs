using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace qwiz
{
    internal class Answer : GameObject
    {
        string Text;
        int Lane;
        bool IsCorrect;
    }
    public Answer(Point position, int Width, int Height) : base(position, Width, Height)
        {
            this.Text = Text;
            this.Lane = Lane;
            this.IsCorrect = IsCorrect; 
        }
    }
