namespace qwiz
{
    
    public class StandardQuestion : BaseQuestion
    {
        public override string Kind => "standard";
        protected override int DefaultTime => 10;

        public StandardQuestion(string text, IReadOnlyList<string> answers, int correctIndex, int time)
            : base(text, answers, correctIndex, time)
        {
        }
    }
}
