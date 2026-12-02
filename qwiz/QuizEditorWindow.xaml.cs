using Microsoft.Win32;
using System.Windows;
using System.Windows.Controls;
using static qwiz.questions_list;

namespace qwiz
{
    public partial class QuizEditorWindow : Window
    {
        private readonly QuestionsList _quiz = new QuestionsList();

        public QuizEditorWindow()
        {
            InitializeComponent();
            QuestionsListBox.ItemsSource = _quiz.Questions;
            Health.Text = _quiz.Lives.ToString();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            _quiz.AddQuestions("", "", "", "", 1);
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.DataContext is questions_qwiz q)
                _quiz.Questions.Remove(q);
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(Health.Text, out int lives) || lives < 1)
            {
                MessageBox.Show("Некорректное количество жизней.");
                return;
            }
            _quiz.Lives = lives;

            QuizStorage.EnsureDirectory();
            SaveFileDialog dialog = new SaveFileDialog
            {
                Title = "Сохранить викторину в каталог",
                Filter = "JSON файлы (*.json)|*.json",
                InitialDirectory = QuizStorage.DirectoryPath,
                FileName = "Новая викторина.json"
            };

            if (dialog.ShowDialog() == true)
            {
                _quiz.SaveToJson(dialog.FileName);
                MessageBox.Show("Викторина сохранена! Она появится в каталоге готовых викторин.");
            }
        }

        private void Test_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Пока заглушка в дальнейшем запуск главной программы." );
        }
    }
}