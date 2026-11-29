using System.Text.Json.Serialization;

namespace qwiz
{
    /// <summary>Плоское представление файла для JSON (то, что лежит на диске).</summary>
    public class QuizDto
    {
        [JsonPropertyName("title")]
        public string? Title { get; set; }

        [JsonPropertyName("lives")]
        public int Lives { get; set; } = 3;

        [JsonPropertyName("questions")]
        public List<QuestionDto>? Questions { get; set; }
    }

    public class QuestionDto
    {
        // Если "type" нет (старые файлы редактора) — считаем вопрос обычным.
        [JsonPropertyName("type")]
        public string? Type { get; set; }

        [JsonPropertyName("question")]
        public string? Question { get; set; }

        [JsonPropertyName("answer1")]
        public string? Answer1 { get; set; }

        [JsonPropertyName("answer2")]
        public string? Answer2 { get; set; }

        [JsonPropertyName("answer3")]
        public string? Answer3 { get; set; }

        // 1, 2 или 3
        [JsonPropertyName("right_answer")]
        public int RightAnswer { get; set; }

        // 0 или отсутствует — время по умолчанию для типа вопроса
        [JsonPropertyName("time")]
        public int Time { get; set; }
    }
}
