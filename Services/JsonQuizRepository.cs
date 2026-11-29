using System.Text.Encodings.Web;
using System.Text.Json;

namespace qwiz
{
    /// <summary>Хранение квиза в JSON-файле.</summary>
    public class JsonQuizRepository : IQuizRepository
    {
        private static readonly JsonSerializerOptions Options = new()
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true,
            // чтобы кириллица в файле писалась как есть, а не \u0412...
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        public QuizData Load(string path)
        {
            if (!File.Exists(path))
                throw new InvalidQuizFileException($"Файл не найден: {path}");

            try
            {
                string json = File.ReadAllText(path);
                QuizDto? dto = JsonSerializer.Deserialize<QuizDto>(json, Options);
                if (dto == null)
                    throw new InvalidQuizFileException("Файл пустой.");

                return QuestionFactory.CreateQuiz(dto);
            }
            catch (JsonException ex)
            {
                throw new InvalidQuizFileException(
                    "Файл повреждён или это не квиз, сохранённый в редакторе.", ex);
            }
            catch (ArgumentException ex)
            {
                throw new InvalidQuizFileException($"Ошибка в данных квиза: {ex.Message}", ex);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                throw new InvalidQuizFileException($"Не удалось прочитать файл: {ex.Message}", ex);
            }
        }

        public void Save(QuizData quiz, string path)
        {
            string json = JsonSerializer.Serialize(QuestionFactory.ToDto(quiz), Options);
            File.WriteAllText(path, json);
        }
    }
}
