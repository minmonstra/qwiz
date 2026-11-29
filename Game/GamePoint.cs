namespace qwiz
{
    /// <summary>Позиция объекта. double, чтобы движение по dt было плавным
    /// (и чтобы не путать с System.Windows.Point).</summary>
    public class GamePoint
    {
        public double X { get; set; }
        public double Y { get; set; }

        public GamePoint(double x, double y)
        {
            X = x;
            Y = y;
        }
    }
}
