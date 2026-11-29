namespace qwiz
{
    /// <summary>Вопрос на скорость: падает быстрее (по умолчанию 5 секунд), даёт больше очков.</summary>
    public class SpeedQuestion : BaseQuestion
    {
        public override string Kind => "speed";
        public override int Points => 20;
        protected override int DefaultTime => 5;

        public SpeedQuestion(string text, IReadOnlyList<string> answers, int correctIndex, int time)
            : base(text, answers, correctIndex, time)
        {
        }
    }
}
