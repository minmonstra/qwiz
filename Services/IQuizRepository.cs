namespace qwiz
{
    public interface IQuizRepository
    {
        /// <exception cref="InvalidQuizFileException">Файл не читается или данные некорректны.</exception>
        QuizData Load(string path);

        void Save(QuizData quiz, string path);
    }
}
