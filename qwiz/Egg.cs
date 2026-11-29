using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace qwiz
{
    public class Egg : GameObject
    {
        private const double PopDuration = 0.2;
        public double Age { get; private set; }
        public double Scale => Math.Min(1.0, Age / PopDuration);

        public Egg() : base(new GamePoint(0, 0), SceneLayout.EggWidth, SceneLayout.EggHeight)
        {
        }

        public void PlaceAt(double x, double y) => MoveTo(x, y);

        public override void Update(double dt) => Age += dt;
    }
}

    }
