using Microsoft.Win32;
using System.Windows;

namespace qwiz
{
    public partial class MainMenuWindow : Window
    {
        private readonly IQuizRepository _repository = new JsonQuizRepository();

        public MainMenuWindow()
        {
            InitializeComponent();
        }

        private void Student_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Title = "Выберите файл квиза",
                Filter = "JSON файлы (*.json)|*.json"
            };
            if (dialog.ShowDialog(this) != true)
                return;

            QuizData quiz;
            try
            {
                quiz = _repository.Load(dialog.FileName);
            }
            catch (InvalidQuizFileException ex)
            {
                MessageBox.Show(this, ex.Message, "Не удалось открыть квиз",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var game = new GameWindow(quiz);
            game.Closed += (s, args) => Show();   // вернулись в меню
            Hide();
            game.Show();
        }

        private void Teacher_Click(object sender, RoutedEventArgs e)
        {
            // TODO (следующий этап): открыть окно редактора из redactor_qwiz
            MessageBox.Show(this, "Редактор будет подключён на следующем этапе.", "Режим для учителей",
                            MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
