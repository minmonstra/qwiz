using System.Text.Json.Serialization;

namespace redactor_qwiz
{
    public class questions_qwiz
    {
        private static int _nextId = 1;

        [JsonIgnore]
        public int Id { get; } = _nextId++;   // уникален для GroupName радиокнопок

        [JsonPropertyName("question")]
        public string Question { get; set; }

        [JsonPropertyName("answer1")]
        public string Answer1 { get; set; }

        [JsonPropertyName("answer2")]
        public string Answer2 { get; set; }

        [JsonPropertyName("answer3")]
        public string Answer3 { get; set; }

        // 1, 2 или 3 — какой ответ правильный
        [JsonPropertyName("right_answer")]
        public int RightAnswer { get; set; }

        // Удобные bool-обёртки для чекбоксов в интерфейсе
        [JsonIgnore]
        public bool IsRight1 { get => RightAnswer == 1; set { if (value) RightAnswer = 1; } }
        [JsonIgnore]
        public bool IsRight2 { get => RightAnswer == 2; set { if (value) RightAnswer = 2; } }
        [JsonIgnore]
        public bool IsRight3 { get => RightAnswer == 3; set { if (value) RightAnswer = 3; } }


        public questions_qwiz(string question, string answer1, string answer2,
                              string answer3, int rightAnswer)
        {
            Question = question;
            Answer1 = answer1;
            Answer2 = answer2;
            Answer3 = answer3;
            RightAnswer = rightAnswer;

        }
    }
}