using System.IO;
using System.Text.Json;

namespace qwiz
{ 
    public class QuizData
    {
        public int Lives { get; }
        public List<IQuestion> Questions { get; }

        public QuizData(int lives, List<IQuestion> questions)
        {
            Lives = Math.Max(1, lives);
            Questions = questions;
        }

   
        public static QuizData LoadFromJson(string path)
        {
            string json = File.ReadAllText(path);
            using JsonDocument document = JsonDocument.Parse(json);
            JsonElement root = document.RootElement;

            int lives = root.TryGetProperty("lives", out JsonElement livesElement)
                ? livesElement.GetInt32()
                : 3;

            var questions = new List<IQuestion>();
            foreach (JsonElement q in root.GetProperty("questions").EnumerateArray())
            {
                string text = q.GetProperty("question").GetString() ?? "";
                string[] answers =
                {
                    q.GetProperty("answer1").GetString() ?? "",
                    q.GetProperty("answer2").GetString() ?? "",
                    q.GetProperty("answer3").GetString() ?? ""
                };
                int correctIndex = q.GetProperty("right_answer").GetInt32() - 1;   // в файле 1..3
                int time = q.TryGetProperty("time", out JsonElement timeElement) ? timeElement.GetInt32() : 0;
                string type = q.TryGetProperty("type", out JsonElement typeElement)
                    ? typeElement.GetString() ?? "standard"
                    : "standard";

                if (type == "speed")
                    questions.Add(new SpeedQuestion(text, answers, correctIndex, time));
                else
                    questions.Add(new StandardQuestion(text, answers, correctIndex, time));
            }

            if (questions.Count == 0)
                throw new InvalidDataException("В файле нет вопросов.");

            return new QuizData(lives, questions);
        }
    }
}
