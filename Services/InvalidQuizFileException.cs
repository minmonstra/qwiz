namespace qwiz
{
    /// <summary>Файл квиза не удалось прочитать или он содержит некорректные данные.
    /// Текст сообщения можно показывать пользователю.</summary>
    public class InvalidQuizFileException : Exception
    {
        public InvalidQuizFileException(string message) : base(message) { }
        public InvalidQuizFileException(string message, Exception inner) : base(message, inner) { }
    }
}
