using static qwiz.Chicken;

namespace qwiz
{
  
    public sealed class SceneLayout
    {
        public const double Width = 1672;
        public const double Height = 941;

        public const double HudHeight = 64;

        public const double ChickenWidth = 128.5;
        public const double ChickenHeight = 150;
        public const double FloorY = 868;            

        public const double EggWidth = 83;
        public const double EggHeight = 100;
        public const double EggGap = 6;              
        public const double EggRowMaxWidth = 360;    

        public const double LaneMargin = 12;       

       
        private static readonly double[] Bounds = { 180, 605, 1060, 1493 };

        public double FieldLeft => Bounds[0];
        public double FieldRight => Bounds[3];
        public double FieldWidth => FieldRight - FieldLeft;

        public double LaneLeft(Lane lane) => Bounds[(int)lane];
        public double LaneWidth(Lane lane) => Bounds[(int)lane + 1] - Bounds[(int)lane];
        public double LaneCenterX(Lane lane) => LaneLeft(lane) + LaneWidth(lane) / 2;

        public double ChickenTop => FloorY - ChickenHeight;

      
        public double CatchLineY => ChickenTop + 25;
 
        public double WaveTop => HudHeight + 8;
    }
}
