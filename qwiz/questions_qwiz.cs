using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace redactor_qwiz
{
    internal class questions_list
    {
        public class QuestionsList
        {
            public ObservableCollection<questions_qwiz> Questions { get; } = new();

            public int Lives { get; set; } = 3;

            public void AddQuestions(
                string question,
                string answer1,
                string answer2,
                string answer3,
                int rightAnswer)
            {
                Questions.Add(
                    new questions_qwiz(
                        question,
                        answer1,
                        answer2,
                        answer3,
                        rightAnswer));
            }

            public void DeleteQuestions(string questionText)
            {
                questions_qwiz? questionToDelete = null;

                foreach (questions_qwiz question in Questions)
                {
                    if (question.Question == questionText)
                    {
                        questionToDelete = question;
                        break;
                    }
                }

                if (questionToDelete != null)
                {
                    Questions.Remove(questionToDelete);
                }
            }

            public List<string> GetListOfQuestions()
            {
                List<string> questionNames = new();

                foreach (questions_qwiz question in Questions)
                {
                    questionNames.Add(question.Question);
                }

                return questionNames;
            }

            public void SaveToJson(string path)
            {
                var data = new
                {
                    lives = Lives,
                    questions = Questions
                };

                string json = JsonSerializer.Serialize(data);
                File.WriteAllText(path, json);
            }

            public void LoadFromJson(string path)
            {
                if (!File.Exists(path))
                {
                    return;
                }

                Questions.Clear();

                string json = File.ReadAllText(path);
                JsonDocument document = JsonDocument.Parse(json);
                JsonElement root = document.RootElement;

                Lives = root.GetProperty("lives").GetInt32();

                foreach (JsonElement questionElement in
                         root.GetProperty("questions").EnumerateArray())
                {
                    string question =
                        questionElement.GetProperty("question").GetString();

                    string answer1 =
                        questionElement.GetProperty("answer1").GetString();

                    string answer2 =
                        questionElement.GetProperty("answer2").GetString();

                    string answer3 =
                        questionElement.GetProperty("answer3").GetString();

                    int rightAnswer =
                        questionElement.GetProperty("right_answer").GetInt32();

                    AddQuestions(
                        question,
                        answer1,
                        answer2,
                        answer3,
                        rightAnswer);
                }
            }
        }
    }
}
