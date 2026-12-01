namespace qwiz
{
    /// <summary>Курица — персонаж игрока. Стоит в одной из трёх колонок и «владеет» яйцами.</summary>
    public class Chicken : GameObject
    {
        private const double MoveSpeed = 2200;   // px/сек

        private readonly SceneLayout _layout;
        private readonly List<Egg> _eggs = new();
        private double _targetX;

        public Lane CurrentLane { get; private set; } = Lane.Center;
        public IReadOnlyList<Egg> Eggs => _eggs;
        public int EggCount => _eggs.Count;

        public enum Lane
        {
            Left = 0,
            Center = 1,
            Right = 2
        }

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

        public bool RemoveEgg()
        {
            if (_eggs.Count == 0)
                return false;

            _eggs.RemoveAt(_eggs.Count - 1);
            LayoutEggs();
            return true;
        }

        public override void Update(double dt)
        {
            double distance = _targetX - X;
            double step = MoveSpeed * dt;
            if (Math.Abs(distance) <= step)
                MoveTo(_targetX, Y);
            else
                MoveTo(X + Math.Sign(distance) * step, Y);

            foreach (Egg egg in _eggs)
                egg.Update(dt);

            LayoutEggs();   // яйца едут за курицей
        }

        /// <summary>Ряд яиц по центру под курицей (если их много — немного перекрываются).</summary>

        private void LayoutEggs()
        {
            int count = _eggs.Count;

            // Расстояние между яйцами
            double step = SceneLayout.EggHeight + SceneLayout.EggGap;

            // Курица поднимается вверх при добавлении яиц
            double chickenTop = _layout.ChickenTop - count * step;

            // Сохраняем положение курицы по горизонтали
            MoveTo(X, chickenTop);

       
            for (int i = 0; i < count; i++)
            {
                double eggX = CenterX - SceneLayout.EggWidth / 2;
                double eggY = Bottom + SceneLayout.EggGap + i * step;

                _eggs[i].PlaceAt(eggX, eggY);
            }
        }

    }
}
