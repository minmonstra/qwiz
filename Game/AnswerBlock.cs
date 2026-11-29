namespace qwiz
{
    /// <summary>Блок с вариантом ответа в одной из колонок.</summary>
    public class AnswerBlock : FallingBlock
    {
        public Lane Lane { get; }
        public bool IsCorrect { get; }

        /// <summary>Меняется после проверки ответа, по нему рендер выбирает цвет.</summary>
        public AnswerState State { get; set; } = AnswerState.Normal;

        public AnswerBlock(string text, Lane lane, bool isCorrect,
                           GamePoint position, double width, double height)
            : base(text, position, width, height)
        {
            Lane = lane;
            IsCorrect = isCorrect;
        }
    }
}
