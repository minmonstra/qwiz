namespace qwiz
{
    /// <summary>Загруженный квиз: название, число жизней и список вопросов.</summary>
    public class QuizData
    {
        public string Title { get; }
        public int Lives { get; }
        public IReadOnlyList<IQuestion> Questions { get; }

        public QuizData(string title, int lives, IEnumerable<IQuestion> questions)
        {
            if (lives < 1)
                throw new ArgumentException("Количество жизней должно быть не меньше 1.", nameof(lives));

            ArgumentNullException.ThrowIfNull(questions);
            var list = questions.ToList();
            if (list.Count == 0)
                throw new ArgumentException("В квизе нет ни одного вопроса.", nameof(questions));

            Title = string.IsNullOrWhiteSpace(title) ? "Квиз" : title.Trim();
            Lives = lives;
            Questions = list;
        }
    }
}
