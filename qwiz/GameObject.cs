using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace qwiz
{
    public abstract class GameObject
    {
        public GamePoint Position { get; }
        public double Width { get; }
        public double Height { get; }

        protected GameObject(GamePoint position, double width, double height)
        {
            ArgumentNullException.ThrowIfNull(position);
            if (width <= 0 || height <= 0)
                throw new ArgumentException("Размеры объекта должны быть положительными.");

            Position = position;
            Width = width;
            Height = height;
        }

        public double X => Position.X;
        public double Y => Position.Y;
        public double Right => X + Width;
        public double Bottom => Y + Height;
        public double CenterX => X + Width / 2;

        /// <param name="dt">Время с прошлого кадра в секундах.</param>
        public abstract void Update(double dt);

        protected void MoveTo(double x, double y)
        {
            Position.X = x;
            Position.Y = y;
        }

        protected void MoveBy(double dx, double dy)
        {
            Position.X += dx;
            Position.Y += dy;
        }
    }
}