namespace qwiz
{
    /// <summary>Любой блок с текстом, который падает вниз (вопрос или ответ).</summary>
    public abstract class FallingBlock : GameObject
    {
        public string Text { get; }

        /// <summary>Скорость падения, px/сек.</summary>
        public double FallSpeed { get; set; }

        protected FallingBlock(string text, GamePoint position, double width, double height)
            : base(position, width, height)
        {
            Text = text;
        }

        public override void Update(double dt) => MoveBy(0, FallSpeed * dt);
    }
}
