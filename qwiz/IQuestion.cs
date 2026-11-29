namespace qwiz
{
    public interface IQuestion
    {
        string Kind { get; }
        string Text { get; }
        IReadOnlyList<string> Answers { get; }
        int CorrectIndex { get; }
        int Time { get; }
        bool IsCorrect(int answerIndex);
    }
}
