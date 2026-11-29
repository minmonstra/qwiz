namespace qwiz
{
    /// <summary>Блок с текстом вопроса (по центру сверху над колонками).</summary>
    public class QuestionBlock : FallingBlock
    {
        public QuestionBlock(string text, GamePoint position, double width, double height)
            : base(text, position, width, height)
        {
        }
    }
}
