namespace qwiz
{
    /// <summary>Статистика одной партии: жизни, яйца, очки. Без графики и без таймеров.</summary>
    public class GameSession
    {
        public int MaxLives { get; }
        public int Lives { get; private set; }
        public int EggCount { get; private set; }
        public int Score { get; private set; }
        public int CorrectCount { get; private set; }
        public int WrongCount { get; private set; }
        public int TotalQuestions { get; }

        /// <summary>Номер текущего вопроса, начиная с 1.</summary>
        public int QuestionNumber { get; private set; }

        public bool IsOutOfLives => Lives <= 0;

        public GameSession(int lives, int totalQuestions)
        {
            MaxLives = lives;
            Lives = lives;
            TotalQuestions = totalQuestions;
        }

        public void NextQuestion() => QuestionNumber++;

        public void RegisterCorrect(int points)
        {
            CorrectCount++;
            EggCount++;
            Score += points;
        }

        public void RegisterWrong()
        {
            WrongCount++;
            Lives = Math.Max(0, Lives - 1);
            EggCount = Math.Max(0, EggCount - 1);
        }
    }
}
