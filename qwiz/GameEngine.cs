using static qwiz.Chicken;

namespace qwiz
{
    /// <summary>Вся логика игры без WPF: падение блоков, проверка ответа, жизни и яйца.</summary>
    public class GameEngine
    {
        private const double QuestionHeight = 90;
        private const double AnswerHeight = 120;
        private const double Gap = 18;
        private const double ResultDelay = 1.0;   // сколько секунд показываем верно/неверно

        private readonly List<GameObject> gameObjects = new();
        private readonly Queue<IQuestion> questions;
        private double resultTimer;

        public SceneLayout Layout { get; } = new SceneLayout();
        public Chicken Chicken { get; }
        public QuestionBlock? QuestionBlock { get; private set; }
        public AnswerBlock[] Answers { get; private set; } = new AnswerBlock[0];

        public int Lives { get; private set; }
        public int TotalQuestions { get; }
        public int QuestionNumber { get; private set; }
        public int CorrectCount { get; private set; }
        public int EggCount => Chicken.EggCount;

        public bool IsFinished { get; private set; }
        public bool IsVictory { get; private set; }

        public GameEngine(QuizData quiz)
        {
            Lives = quiz.Lives;
            TotalQuestions = quiz.Questions.Count;
            questions = new Queue<IQuestion>(quiz.Questions);

            Chicken = new Chicken(Layout);
            AddGameObject(Chicken);
            NextQuestion();
        }

        public void AddGameObject(GameObject gameObject) => gameObjects.Add(gameObject);

        public void RemoveGameObject(GameObject gameObject) => gameObjects.Remove(gameObject);

        public void MoveLeft()
        {
            if (!IsFinished && resultTimer <= 0)
                Chicken.MoveLeft();
        }

        public void MoveRight()
        {
            if (!IsFinished && resultTimer <= 0)
                Chicken.MoveRight();
        }

    
        public void Update(double dt)
        {
            if (IsFinished)
                return;

            dt = Math.Min(dt, 0.1);    

            foreach (GameObject gameObject in gameObjects.ToArray())
                gameObject.Update(dt);

            if (resultTimer > 0)        
            {
                resultTimer -= dt;
                if (resultTimer <= 0)
                    NextQuestion();
                return;
            }

            if (Answers.Length > 0 && Answers[0].Bottom >= Layout.CatchLineY)
                CheckAnswer();
        }

        private void CheckAnswer()
        {
            AnswerBlock chosen = Answers[(int)Chicken.CurrentLane];

            QuestionBlock!.FallSpeed = 0;
            foreach (AnswerBlock answer in Answers)
            {
                answer.FallSpeed = 0;
                if (answer.IsCorrect)
                    answer.State = AnswerState.Correct;
            }

            if (chosen.IsCorrect)
            {
                CorrectCount++;
                Chicken.AddEgg();
            }
            else
            {
                chosen.State = AnswerState.Wrong;
                Lives--;
                Chicken.RemoveEgg();
            }

            resultTimer = ResultDelay;
        }

        private void NextQuestion()
        {
            RemoveBlocks();

            if (Lives <= 0)
            {
                IsFinished = true;
                IsVictory = false;
                return;
            }
            if (questions.Count == 0)
            {
                IsFinished = true;
                IsVictory = true;
                return;
            }

            IQuestion question = questions.Dequeue();
            QuestionNumber++;

            double top = Layout.WaveTop;
            QuestionBlock = new QuestionBlock(
                question.Text,
                new GamePoint(Layout.FieldLeft + SceneLayout.LaneMargin, top),
                Layout.FieldWidth - 2 * SceneLayout.LaneMargin,
                QuestionHeight);

            double answersTop = top + QuestionHeight + Gap;
            Answers = new AnswerBlock[3];

            // Создаём список исходных индексов ответов
            int[] indexes = { 0, 1, 2 };

            // Перемешиваем ответы случайным образом
            Random.Shared.Shuffle(indexes);

            for (int i = 0; i < 3; i++)
            {
                Lane lane = (Lane)i;

                // Получаем исходный индекс ответа
                int answerIndex = indexes[i];

                Answers[i] = new AnswerBlock(
                    question.Answers[answerIndex],
                    answerIndex + 1,
                    lane,
                    question.IsCorrect(answerIndex),
                    new GamePoint(
                        Layout.LaneLeft(lane) + SceneLayout.LaneMargin,
                        answersTop),
                    Layout.LaneWidth(lane) - 2 * SceneLayout.LaneMargin,
                    AnswerHeight);
            }

            double distance = Layout.CatchLineY - (answersTop + AnswerHeight);
            double speed = distance / Math.Max(1, question.Time);
            // Вопрос остаётся неподвижным в верхней части экрана
            QuestionBlock.FallSpeed = 0;

            // Варианты ответов падают быстрее
            foreach (AnswerBlock answer in Answers)
                answer.FallSpeed = speed * 3;

            AddGameObject(QuestionBlock);
            foreach (AnswerBlock answer in Answers)
                AddGameObject(answer);
        }

        private void RemoveBlocks()
        {
            if (QuestionBlock != null)
                RemoveGameObject(QuestionBlock);
            foreach (AnswerBlock answer in Answers)
                RemoveGameObject(answer);

            QuestionBlock = null;
            Answers = new AnswerBlock[0];
        }
    }
}
