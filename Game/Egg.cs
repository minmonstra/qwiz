namespace qwiz
{
    /// <summary>Яйцо под курицей. Положением яиц управляет сама курица.</summary>
    public class Egg : GameObject
    {
        private const double PopDuration = 0.2;

        /// <summary>Сколько секунд яйцо существует (для анимации «появления»).</summary>
        public double Age { get; private set; }

        /// <summary>0..1 — масштаб при появлении.</summary>
        public double Scale => Math.Min(1.0, Age / PopDuration);

        public Egg() : base(new GamePoint(0, 0), SceneLayout.EggWidth, SceneLayout.EggHeight)
        {
        }

        public void PlaceAt(double x, double y) => MoveTo(x, y);

        public override void Update(double dt) => Age += dt;
    }
}
