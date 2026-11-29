namespace qwiz
{
    /// <summary>
    /// Геометрия сцены в «логических» пикселях (размер = размер background.png).
    /// Окно потом масштабирует всё через Viewbox, поэтому пересчитывать координаты не нужно.
    /// Границы колонок подогнаны под пунктирные линии на фоне.
    /// </summary>
    public sealed class SceneLayout
    {
        public const double Width = 1672;
        public const double Height = 941;

        public const double HudHeight = 64;

        public const double ChickenWidth = 128.5;
        public const double ChickenHeight = 150;
        public const double FloorY = 868;           // уровень лап курицы

        public const double EggWidth = 43;
        public const double EggHeight = 50;
        public const double EggGap = 6;             // зазор между курицей и яйцами
        public const double EggRowMaxWidth = 360;   // ряд яиц не шире колонки

        public const double LaneMargin = 12;        // отступ блоков от линий колонки

        // x-координаты четырёх вертикальных линий: левая граница, две внутренние, правая граница
        private static readonly double[] Bounds = { 180, 605, 1060, 1493 };

        public double FieldLeft => Bounds[0];
        public double FieldRight => Bounds[3];
        public double FieldWidth => FieldRight - FieldLeft;

        public double LaneLeft(Lane lane) => Bounds[(int)lane];
        public double LaneWidth(Lane lane) => Bounds[(int)lane + 1] - Bounds[(int)lane];
        public double LaneCenterX(Lane lane) => LaneLeft(lane) + LaneWidth(lane) / 2;

        public double ChickenTop => FloorY - ChickenHeight;

        /// <summary>Когда низ блоков ответов доходит до этой линии — ответ засчитывается.</summary>
        public double CatchLineY => ChickenTop + 25;

        /// <summary>Верх нового блока с вопросом (под панелью HUD).</summary>
        public double WaveTop => HudHeight + 8;
    }
}
