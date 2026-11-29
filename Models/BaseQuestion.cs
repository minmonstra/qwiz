namespace qwiz
{
    /// <summary>
    /// Общая часть всех вопросов: хранение данных и проверка корректности.
    /// Наследники отличаются типом, временем по умолчанию и очками.
    /// </summary>
    public abstract class BaseQuestion : IQuestion
    {
        public const int AnswersCount = 3;

        private readonly string[] _answers;

        public string Text { get; }
        public IReadOnlyList<string> Answers => _answers;
        public int CorrectIndex { get; }
        public int Time { get; }

        public abstract string Kind { get; }
        public abstract int Points { get; }

        /// <summary>Время, если в файле оно не указано или равно 0.</summary>
        protected abstract int DefaultTime { get; }

        /// <param name="correctIndex">Индекс правильного ответа, начиная с 0.</param>
        protected BaseQuestion(string text, IReadOnlyList<string> answers, int correctIndex, int time)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new ArgumentException("Текст вопроса не может быть пустым.", nameof(text));

            if (answers == null || answers.Count != AnswersCount)
                throw new ArgumentException($"Нужно ровно {AnswersCount} варианта ответа.", nameof(answers));

            if (answers.Any(a => string.IsNullOrWhiteSpace(a)))
                throw new ArgumentException("Варианты ответа не могут быть пустыми.", nameof(answers));

            if (correctIndex < 0 || correctIndex >= AnswersCount)
                throw new ArgumentOutOfRangeException(nameof(correctIndex),
                    "Правильный ответ должен быть числом от 1 до 3.");

            Text = text.Trim();
            _answers = answers.Select(a => a.Trim()).ToArray();
            CorrectIndex = correctIndex;
            Time = time > 0 ? time : DefaultTime;
        }

        public bool IsCorrect(int answerIndex) => answerIndex == CorrectIndex;
    }
}
