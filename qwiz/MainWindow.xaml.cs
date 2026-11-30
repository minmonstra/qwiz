using Microsoft.Win32;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace qwiz
{
    /// <summary>Единственное окно: главное меню, игра и экран результата.</summary>
    public partial class MainWindow : Window
    {
        private static readonly Brush QuestionFill = new SolidColorBrush(Color.FromRgb(0x3D, 0x2C, 0x8D));
        private static readonly Brush AnswerFill = new SolidColorBrush(Color.FromRgb(0xCF, 0xE2, 0xF3));
        private static readonly Brush CorrectFill = new SolidColorBrush(Color.FromRgb(0x8C, 0xF2, 0x9B));
        private static readonly Brush WrongFill = new SolidColorBrush(Color.FromRgb(0xFF, 0x8A, 0x8A));
        private static readonly Brush TextDark = new SolidColorBrush(Color.FromRgb(0x1F, 0x4E, 0x79));

        private readonly BitmapImage chickenImage = LoadImage("chicken.png");
        private readonly BitmapImage eggImage = LoadImage("egg.png");

        private QuizData? quiz;
        private GameEngine? engine;
        private TimeSpan lastFrame;

        public MainWindow()
        {
            InitializeComponent();
        }

        // ---------- меню ----------

        private void Student_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Title = "Выберите файл квиза",
                Filter = "JSON файлы (*.json)|*.json"
            };
            if (dialog.ShowDialog() != true)
                return;

            try
            {
                quiz = QuizData.LoadFromJson(dialog.FileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось прочитать файл квиза.\n" + ex.Message,
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            StartGame();
        }

        private void Teacher_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Редактор будет подключён позже.", "Режим для учителей");
        }

        private void Again_Click(object sender, RoutedEventArgs e) => StartGame();

        private void ToMenu_Click(object sender, RoutedEventArgs e)
        {
            ResultPanel.Visibility = Visibility.Collapsed;
            GameView.Visibility = Visibility.Collapsed;
            MenuPanel.Visibility = Visibility.Visible;
        }

        // ---------- игра ----------

        private void StartGame()
        {
            engine = new GameEngine(quiz!);

            MenuPanel.Visibility = Visibility.Collapsed;
            ResultPanel.Visibility = Visibility.Collapsed;
            GameView.Visibility = Visibility.Visible;

            lastFrame = TimeSpan.Zero;
            CompositionTarget.Rendering -= OnRendering;
            CompositionTarget.Rendering += OnRendering;
        }

        /// <summary>Игровой цикл: WPF вызывает этот метод перед каждым кадром.</summary>
        private void OnRendering(object? sender, EventArgs e)
        {
            if (engine == null)
                return;

            TimeSpan now = ((RenderingEventArgs)e).RenderingTime;
            if (lastFrame == TimeSpan.Zero)
            {
                lastFrame = now;
                return;
            }
            double dt = (now - lastFrame).TotalSeconds;
            lastFrame = now;

            engine.Update(dt);
            Draw();
         

            if (engine.IsFinished)
            {
                CompositionTarget.Rendering -= OnRendering;
                ShowResult();
            }
        }

        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (engine == null || GameView.Visibility != Visibility.Visible)
                return;

            if (e.Key == Key.Left)
            {
                engine.MoveLeft();
                e.Handled = true;
            }
            else if (e.Key == Key.Right)
            {
                engine.MoveRight();
                e.Handled = true;
            }
        }

      

        private void ShowResult()
        {
            ResultTitle.Text = engine!.IsVictory ? "Победа!" : "Игра окончена";
            ResultText.Text = $"Верных ответов: {engine.CorrectCount} из {engine.TotalQuestions}\n" +
                              $"Яиц собрано: {engine.EggCount}";
            ResultPanel.Visibility = Visibility.Visible;
        }

        // ---------- отрисовка: каждый кадр перерисовываем все объекты заново ----------

        private void Draw()
        {
            Scene.Children.Clear();

            foreach (Egg egg in engine!.Chicken.Eggs)
                DrawImage(eggImage, egg);
            DrawImage(chickenImage, engine.Chicken);

            if (engine.QuestionBlock != null)
                DrawBlock(engine.QuestionBlock, QuestionFill, Brushes.White, 30);

            foreach (AnswerBlock answer in engine.Answers)
            {
                Brush fill = answer.State == AnswerState.Correct ? CorrectFill
                           : answer.State == AnswerState.Wrong ? WrongFill
                           : AnswerFill;
                DrawBlock(answer, fill, TextDark, 26);
            }
        }

        private void DrawImage(BitmapImage source, GameObject obj)
        {
            var image = new Image { Source = source, Width = obj.Width, Height = obj.Height, Stretch = Stretch.Fill };
            Canvas.SetLeft(image, obj.X);
            Canvas.SetTop(image, obj.Y);
            Scene.Children.Add(image);
        }

        private void DrawBlock(Answer_question_block block, Brush fill, Brush textColor, double fontSize)
        {
            var text = new TextBlock
            {
                Text = block.Text,
                Foreground = textColor,
                FontSize = block.Text.Length > 45 ? fontSize * 0.7 : fontSize,   // длинный текст — мельче
                TextWrapping = TextWrapping.Wrap,
                TextAlignment = TextAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            var border = new Border
            {
                Width = block.Width,
                Height = block.Height,
                Background = fill,
                BorderBrush = Brushes.SteelBlue,
                BorderThickness = new Thickness(4),
                CornerRadius = new CornerRadius(14),
                Padding = new Thickness(10, 4, 10, 4),
                Child = text
            };
            Canvas.SetLeft(border, block.X);
            Canvas.SetTop(border, block.Y);
            Scene.Children.Add(border);
        }

        private static BitmapImage LoadImage(string fileName)
        {
            return new BitmapImage(new Uri($"pack://application:,,,/Assets/{fileName}", UriKind.Absolute));
        }
    }
}
