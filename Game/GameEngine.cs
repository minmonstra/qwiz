namespace qwiz
{
    /// <summary>
    /// Логика игры без WPF: двигает объекты, проверяет ответы, ведёт статистику.
    /// Интерфейс (GameWindow) только вызывает Update и подписывается на события.
    /// </summary>
    public class GameEngine
    {
        private const double FeedbackDelay = 1.0;   // сколько показываем верно/неверно
        private const double MaxFrameTime = 0.1;    // защита от «прыжка» после фриза

        private readonly List<GameObject> _gameObjects = new();
        private readonly Queue<IQuestion> _questions;
        private readonly SceneLayout _layout;
        private readonly Random _random;

        private double _feedbackTimer;
        private GameState _stateBeforePause;

        public GameSession Session { get; }
        public Chicken Chicken { get; }
        public QuestionWave? CurrentWave { get; private set; }
        public GameState State { get; private set; } = GameState.NotStarted;
        public IReadOnlyList<GameObject> GameObjects => _gameObjects;

        /// <summary>Создана новая волна вопроса.</summary>
        public event Action<QuestionWave>? WaveSpawned;

        /// <summary>Ответ проверен; параметр — правильно ли.</summary>
        public event Action<bool>? AnswerChecked;

        /// <summary>Изменились жизни, яйца, очки или номер вопроса.</summary>
        public event Action? StatsChanged;

        /// <summary>Игра закончилась: Victory или Defeat.</summary>
        public event Action<GameState>? GameFinished;

        public GameEngine(QuizData quiz, SceneLayout layout, Random? random = null)
        {
            ArgumentNullException.ThrowIfNull(quiz);
            ArgumentNullException.ThrowIfNull(layout);

            _layout = layout;
            _random = random ?? new Random();
            _questions = new Queue<IQuestion>(quiz.Questions.OrderBy(_ => _random.Next()));

            Session = new GameSession(quiz.Lives, quiz.Questions.Count);
            Chicken = new Chicken(layout);
            AddGameObject(Chicken);
        }

        public void AddGameObject(GameObject gameObject) => _gameObjects.Add(gameObject);

        public void RemoveGameObject(GameObject gameObject) => _gameObjects.Remove(gameObject);

        public void Start()
        {
            if (State != GameState.NotStarted)
                return;

            SpawnNextWave();
            State = GameState.Playing;
            StatsChanged?.Invoke();
        }

        public void Update(double dt)
        {
            if (State != GameState.Playing && State != GameState.ShowingResult)
                return;

            dt = Math.Min(dt, MaxFrameTime);

            foreach (GameObject gameObject in _gameObjects.ToArray())
                gameObject.Update(dt);

            if (State == GameState.Playing)
            {
                if (CurrentWave != null && CurrentWave.HasReachedChicken)
                    CheckAnswer();
            }
            else   // ShowingResult
            {
                _feedbackTimer -= dt;
                if (_feedbackTimer <= 0)
                    Advance();
            }
        }

        public void MoveChickenLeft()
        {
            if (State == GameState.Playing)
                Chicken.MoveLeft();
        }

        public void MoveChickenRight()
        {
            if (State == GameState.Playing)
                Chicken.MoveRight();
        }

        public void TogglePause()
        {
            if (State == GameState.Paused)
            {
                State = _stateBeforePause;
            }
            else if (State == GameState.Playing || State == GameState.ShowingResult)
            {
                _stateBeforePause = State;
                State = GameState.Paused;
            }
        }

        private void SpawnNextWave()
        {
            var wave = new QuestionWave(_questions.Dequeue(), _layout, _random);
            CurrentWave = wave;
            AddGameObject(wave);
            Session.NextQuestion();
            WaveSpawned?.Invoke(wave);
        }

        private void CheckAnswer()
        {
            bool correct = CurrentWave!.Resolve(Chicken.CurrentLane);

            if (correct)
            {
                Session.RegisterCorrect(CurrentWave.Source.Points);
                Chicken.AddEgg();
            }
            else
            {
                Session.RegisterWrong();
                Chicken.RemoveEgg();
                Chicken.Hurt();
            }

            State = GameState.ShowingResult;
            _feedbackTimer = FeedbackDelay;

            AnswerChecked?.Invoke(correct);
            StatsChanged?.Invoke();
        }

        /// <summary>После паузы с результатом: следующий вопрос или конец игры.</summary>
        private void Advance()
        {
            if (CurrentWave != null)
                RemoveGameObject(CurrentWave);
            CurrentWave = null;

            if (Session.IsOutOfLives)
            {
                Finish(GameState.Defeat);
            }
            else if (_questions.Count == 0)
            {
                Finish(GameState.Victory);
            }
            else
            {
                SpawnNextWave();
                State = GameState.Playing;
                StatsChanged?.Invoke();
            }
        }

        private void Finish(GameState result)
        {
            State = result;
            GameFinished?.Invoke(result);
        }
    }
}
