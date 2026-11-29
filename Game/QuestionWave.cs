namespace qwiz
{
    /// <summary>
    /// «Волна» = блок вопроса + три блока ответов, которые падают вместе.
    /// Скорость считается так, чтобы блоки дошли до курицы ровно за question.Time секунд.
    /// </summary>
    public class QuestionWave : GameObject
    {
        private const double QuestionHeight = 90;
        private const double AnswerHeight = 120;
        private const double Gap = 18;

        private readonly SceneLayout _layout;
        private readonly AnswerBlock[] _answers = new AnswerBlock[BaseQuestion.AnswersCount];

        public IQuestion Source { get; }
        public QuestionBlock QuestionBlock { get; }
        public IReadOnlyList<AnswerBlock> Answers => _answers;
        public double FallSpeed { get; private set; }
        public bool IsResolved { get; private set; }

        public double AnswersBottom => _answers[0].Bottom;

        /// <summary>Блоки дошли до курицы, пора проверять ответ.</summary>
        public bool HasReachedChicken => !IsResolved && AnswersBottom >= _layout.CatchLineY;

        public QuestionWave(IQuestion question, SceneLayout layout, Random random)
            : base(new GamePoint(layout.FieldLeft, layout.WaveTop),
                   layout.FieldWidth, QuestionHeight + Gap + AnswerHeight)
        {
            ArgumentNullException.ThrowIfNull(question);
            Source = question;
            _layout = layout;

            double top = layout.WaveTop;
            QuestionBlock = new QuestionBlock(
                question.Text,
                new GamePoint(layout.FieldLeft + SceneLayout.LaneMargin, top),
                layout.FieldWidth - 2 * SceneLayout.LaneMargin,
                QuestionHeight);

            // Перемешиваем порядок, чтобы правильный ответ не всегда был в одной колонке
            int[] order = Enumerable.Range(0, BaseQuestion.AnswersCount)
                                    .OrderBy(_ => random.Next())
                                    .ToArray();

            double answersTop = top + QuestionHeight + Gap;
            for (int i = 0; i < _answers.Length; i++)
            {
                var lane = (Lane)i;
                int originalIndex = order[i];
                _answers[i] = new AnswerBlock(
                    question.Answers[originalIndex],
                    lane,
                    question.IsCorrect(originalIndex),
                    new GamePoint(layout.LaneLeft(lane) + SceneLayout.LaneMargin, answersTop),
                    layout.LaneWidth(lane) - 2 * SceneLayout.LaneMargin,
                    AnswerHeight);
            }

            double distance = layout.CatchLineY - AnswersBottom;
            FallSpeed = distance / Math.Max(1, question.Time);
            SetBlocksSpeed(FallSpeed);
        }

        public override void Update(double dt)
        {
            QuestionBlock.Update(dt);
            foreach (AnswerBlock answer in _answers)
                answer.Update(dt);

            MoveBy(0, FallSpeed * dt);
        }

        /// <summary>Проверить ответ: остановить блоки и подсветить результат.</summary>
        /// <returns>true, если курица стоит под правильным ответом.</returns>
        public bool Resolve(Lane chosenLane)
        {
            if (IsResolved)
                throw new InvalidOperationException("Ответ на этот вопрос уже проверен.");

            IsResolved = true;
            FallSpeed = 0;
            SetBlocksSpeed(0);

            AnswerBlock chosen = _answers[(int)chosenLane];
            foreach (AnswerBlock answer in _answers)
            {
                if (answer.IsCorrect)
                    answer.State = AnswerState.Correct;
            }
            if (!chosen.IsCorrect)
                chosen.State = AnswerState.Wrong;

            return chosen.IsCorrect;
        }

        private void SetBlocksSpeed(double speed)
        {
            QuestionBlock.FallSpeed = speed;
            foreach (AnswerBlock answer in _answers)
                answer.FallSpeed = speed;
        }
    }
}
