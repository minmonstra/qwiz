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
       
        }


        public bool RemoveEgg()
        {
            if (_eggs.Count == 0)
                return false;

            _eggs.RemoveAt(_eggs.Count - 1);
          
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

            
        }


        
    }
}
