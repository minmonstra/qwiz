using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
 

namespace qwiz
{
    abstract class GameObject
    {
        private Point position; 
        private int Width; 
        private int Height;

    }
    public GameObject(Point position, int Width, int Height)
    {
        this.position = position;
        this.Width = Width;
        this.Height = Height;
        }
    public class Point
    {
        public int X { get; set; }
        public int Y { get; set; }
        public Point(int x, int y)
        {
            X = x;
            Y = y;
        }
    }


}   
