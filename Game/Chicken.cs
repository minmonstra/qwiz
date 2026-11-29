namespace qwiz
{
    /// <summary>Курица — персонаж игрока. Стоит в одной из трёх колонок и «владеет» яйцами.</summary>
    public class Chicken : GameObject
    {
        private const double MoveSpeed = 2200;   // px/сек, переезд между колонками ~0.2 с
        private const double HurtDuration = 0.6;

        private readonly SceneLayout _layout;
        private readonly List<Egg> _eggs = new();
        private double _targetX;

        public Lane CurrentLane { get; private set; } = Lane.Center;
        public IReadOnlyList<Egg> Eggs => _eggs;
        public int EggCount => _eggs.Count;

        /// <summary>Сколько ещё секунд курица «мигает» после ошибки.</summary>
        public double HurtTime { get; private set; }
        public bool IsHurt => HurtTime > 0;

        public Chicken(SceneLayout layout)
            : base(new GamePoint(layout.LaneCenterX(Lane.Center) - SceneLayout.ChickenWidth / 2,
                                 layout.ChickenTop),
                   SceneLayout.ChickenWidth, SceneLayout.ChickenHeight)
        {
            _layout = layout;
            _targetX = X;
        }

        public bool MoveLeft() => TryChangeLane(-1);
        public bool MoveRight() => TryChangeLane(+1);

        private bool TryChangeLane(int direction)
        {
            int next = (int)CurrentLane + direction;
            if (next < (int)Lane.Left || next > (int)Lane.Right)
                return false;

            CurrentLane = (Lane)next;
            _targetX = _layout.LaneCenterX(CurrentLane) - Width / 2;
            return true;
        }

        public void AddEgg()
        {
            _eggs.Add(new Egg());
            LayoutEggs();
        }

        /// <returns>true, если яйцо было и его забрали.</returns>
        public bool RemoveEgg()
        {
            if (_eggs.Count == 0)
                return false;

            _eggs.RemoveAt(_eggs.Count - 1);
            LayoutEggs();
            return true;
        }

        public void Hurt() => HurtTime = HurtDuration;

        public override void Update(double dt)
        {
            double distance = _targetX - X;
            double step = MoveSpeed * dt;
            if (Math.Abs(distance) <= step)
                MoveTo(_targetX, Y);
            else
                MoveTo(X + Math.Sign(distance) * step, Y);

            if (HurtTime > 0)
                HurtTime = Math.Max(0, HurtTime - dt);

            foreach (Egg egg in _eggs)
                egg.Update(dt);

            LayoutEggs();
        }

        /// <summary>Ряд яиц по центру под курицей; если яиц много — они немного перекрываются.</summary>
        private void LayoutEggs()
        {
            int count = _eggs.Count;
            if (count == 0)
                return;

            double step = count == 1
                ? 0
                : Math.Min(SceneLayout.EggWidth * 0.95,
                           (SceneLayout.EggRowMaxWidth - SceneLayout.EggWidth) / (count - 1));

            double rowWidth = SceneLayout.EggWidth + step * (count - 1);
            double left = CenterX - rowWidth / 2;
            double top = Bottom + SceneLayout.EggGap;

            for (int i = 0; i < count; i++)
                _eggs[i].PlaceAt(left + step * i, top);
        }
    }
}
