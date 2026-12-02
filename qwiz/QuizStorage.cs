using System.IO;

namespace qwiz
{
    /// <summary>Общее место хранения викторин, созданных в редакторе.</summary>
    public static class QuizStorage
    {
        public static string DirectoryPath => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "QuizGame", "Quizzes");

        public static void EnsureDirectory()
        {
            Directory.CreateDirectory(DirectoryPath);
        }
    }

    /// <summary>Элемент списка доступных викторин в главном меню.</summary>
    public class QuizCatalogItem
    {
        public string Title { get; set; } = string.Empty;
        public string Details { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
    }
}
