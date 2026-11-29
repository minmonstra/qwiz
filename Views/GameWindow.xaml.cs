using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace qwiz
{
    /// <summary>Окно игры: ловит клавиши, запускает игровой цикл, показывает HUD.</summary>
    public partial class GameWindow : Window
    {
        private readonly QuizData _quiz;
        private readonly SceneLayout _layout = new();
        private readonly GameRenderer _renderer;

        private GameEngine? _engine;
        private TimeSpan _lastFrame = TimeSpan.Zero;
        private Action _primaryAction = () => { };

        public GameWindow(QuizData quiz)
        {
            InitializeComponent();
            _quiz = quiz;
            _renderer = new GameRenderer(Scene);

            Title = $"Квиз — {quiz.Title}";
            Loaded += (s, e) => StartGame();
            Closed += (s, e) => CompositionTarget.Rendering -= OnRendering;
            PreviewKeyDown += OnPreviewKeyDown;
        }

        // ---------- запуск / перезапуск ----------

        private void StartGame()
        {
            if (_engine != null)
            {
                _engine.StatsChanged -= UpdateHud;
                _engine.GameFinished -= OnGameFinished;
            }

            _renderer.Clear();
            _engine = new GameEngine(_quiz, _layout);
            _engine.StatsChanged += UpdateHud;
            _engine.GameFinished += OnGameFinished;

            Overlay.Visibility = Visibility.Collapsed;
            _engine.Start();
            UpdateHud();

            _lastFrame = TimeSpan.Zero;
            CompositionTarget.Rendering -= OnRendering;
            CompositionTarget.Rendering += OnRendering;
        }

        // ---------- игровой цикл: вызывается WPF перед каждой отрисовкой кадра ----------

        private void OnRendering(object? sender, EventArgs e)
        {
            if (_engine == null)
                return;

            TimeSpan now = ((RenderingEventArgs)e).RenderingTime;
            if (_lastFrame == TimeSpan.Zero)
            {
                _lastFrame = now;
                return;
            }

            double dt = (now - _lastFrame).TotalSeconds;
            _lastFrame = now;

            _engine.Update(dt);
            _renderer.Render(_engine);
        }

        // ---------- управление ----------

        private void OnPreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (_engine == null)
                return;

            switch (e.Key)
            {
                case Key.Left:
                    _engine.MoveChickenLeft();
                    e.Handled = true;
                    break;
                case Key.Right:
                    _engine.MoveChickenRight();
                    e.Handled = true;
                    break;
                case Key.Escape:
                    TogglePause();
                    e.Handled = true;
                    break;
            }
        }

        private void TogglePause()
        {
            if (_engine == null || _engine.State == GameState.Victory || _engine.State == GameState.Defeat)
                return;

            _engine.TogglePause();

            if (_engine.State == GameState.Paused)
            {
                ShowOverlay("Пауза", "Esc — продолжить", "Продолжить", TogglePause);
            }
            else
            {
                Overlay.Visibility = Visibility.Collapsed;
            }
        }

        // ---------- HUD и итоговый экран ----------

        private void UpdateHud()
        {
            if (_engine == null)
                return;

            GameSession s = _engine.Session;
            LivesText.Text = "Жизни: " + string.Concat(Enumerable.Repeat("❤ ", s.Lives)).TrimEnd();
            ProgressText.Text = $"Вопрос {s.QuestionNumber} из {s.TotalQuestions}";
            EggsText.Text = $"Яиц: {s.EggCount}";
            ScoreText.Text = $"Очки: {s.Score}";
        }

        private void OnGameFinished(GameState result)
        {
            GameSession s = _engine!.Session;
            string title = result == GameState.Victory ? "Победа!" : "Игра окончена";
            string stats =
                $"Верных ответов: {s.CorrectCount} из {s.TotalQuestions}\n" +
                $"Ошибок: {s.WrongCount}\n" +
                $"Яиц собрано: {s.EggCount}\n" +
                $"Очки: {s.Score}";

            ShowOverlay(title, stats, "Играть снова", StartGame);
        }

        private void ShowOverlay(string title, string stats, string primaryText, Action primaryAction)
        {
            OverlayTitle.Text = title;
            OverlayStats.Text = stats;
            OverlayPrimaryButton.Content = primaryText;
            _primaryAction = primaryAction;
            Overlay.Visibility = Visibility.Visible;
        }

        private void OverlayPrimary_Click(object sender, RoutedEventArgs e) => _primaryAction();

        private void OverlayMenu_Click(object sender, RoutedEventArgs e) => Close();
    }
}
