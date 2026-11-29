namespace qwiz
{
    /// <summary>Обычный вопрос: время на размышление по умолчанию 10 секунд.</summary>
    public class StandardQuestion : BaseQuestion
    {
        public override string Kind => "standard";
        public override int Points => 10;
        protected override int DefaultTime => 10;

        public StandardQuestion(string text, IReadOnlyList<string> answers, int correctIndex, int time)
            : base(text, answers, correctIndex, time)
        {
        }
    }
}
