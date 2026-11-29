namespace qwiz
{
    /// <summary>Паттерн «Фабрика»: превращает DTO из JSON в нужный класс вопроса и обратно.</summary>
    public static class QuestionFactory
    {
        public static IQuestion Create(QuestionDto dto)
        {
            var answers = new[] { dto.Answer1 ?? "", dto.Answer2 ?? "", dto.Answer3 ?? "" };
            int correctIndex = dto.RightAnswer - 1;   // в файле 1..3, внутри 0..2
            string type = (dto.Type ?? "standard").Trim().ToLowerInvariant();

            IQuestion question = type switch
            {
                "standard" => new StandardQuestion(dto.Question ?? "", answers, correctIndex, dto.Time),
                "speed" => new SpeedQuestion(dto.Question ?? "", answers, correctIndex, dto.Time),
                _ => throw new ArgumentException($"Неизвестный тип вопроса «{dto.Type}».")
            };
            return question;
        }

        public static QuizData CreateQuiz(QuizDto dto)
        {
            if (dto.Questions == null || dto.Questions.Count == 0)
                throw new InvalidQuizFileException("В файле нет вопросов.");

            if (dto.Lives < 1)
                throw new InvalidQuizFileException("Количество жизней в файле должно быть не меньше 1.");

            var questions = new List<IQuestion>();
            for (int i = 0; i < dto.Questions.Count; i++)
            {
                try
                {
                    questions.Add(Create(dto.Questions[i]));
                }
                catch (ArgumentException ex)
                {
                    throw new InvalidQuizFileException($"Вопрос №{i + 1}: {ex.Message}", ex);
                }
            }
            return new QuizData(dto.Title ?? "", dto.Lives, questions);
        }

        public static QuestionDto ToDto(IQuestion q) => new()
        {
            Type = q.Kind,
            Question = q.Text,
            Answer1 = q.Answers[0],
            Answer2 = q.Answers[1],
            Answer3 = q.Answers[2],
            RightAnswer = q.CorrectIndex + 1,
            Time = q.Time
        };

        public static QuizDto ToDto(QuizData quiz) => new()
        {
            Title = quiz.Title,
            Lives = quiz.Lives,
            Questions = quiz.Questions.Select(ToDto).ToList()
        };
    }
}
