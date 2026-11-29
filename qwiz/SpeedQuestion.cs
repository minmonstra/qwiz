namespace qwiz
{
    //Вопрос на скорость
    public class SpeedQuestion : BaseQuestion
    {
        public override string Kind => "speed";
 
        protected override int DefaultTime => 5;

        public SpeedQuestion(string text, IReadOnlyList<string> answers, int correctIndex, int time)
            : base(text, answers, correctIndex, time)
        {
        }
    }
}
