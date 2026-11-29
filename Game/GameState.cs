namespace qwiz
{
    public enum GameState
    {
        NotStarted,
        Playing,        // блок с вопросом падает
        ShowingResult,  // показываем верно/неверно перед следующим вопросом
        Paused,
        Victory,
        Defeat
    }

    public enum AnswerState
    {
        Normal,
        Correct,
        Wrong
    }
}
