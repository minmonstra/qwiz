using static qwiz.Chicken;

namespace qwiz
{
    public enum AnswerState
    {
        Normal,
        Correct,
        Wrong
    }

    /// <summary>Блок с текстом, который падает вниз (вопрос или вариант ответа).</summary>
    public abstract class Answer_question_block : GameObject
    {
        public string Text { get; }

        /// <summary>Скорость падения, px/сек.</summary>
        public double FallSpeed { get; set; }

        protected Answer_question_block(string text, GamePoint position, double width, double height)
            : base(position, width, height)
        {
            Text = text;
        }

        public override void Update(double dt) => MoveBy(0, FallSpeed * dt);


    }

    public class QuestionBlock : Answer_question_block
    {
        public QuestionBlock(string text, GamePoint position, double width, double height)
            : base(text, position, width, height)
        {
        }
    }



    public class AnswerBlock : Answer_question_block
    {
        public Lane Lane { get; }
        public bool IsCorrect { get; }

        /// <summary>Меняется после проверки ответа — по нему выбирается цвет.</summary>
        public AnswerState State { get; set; } = AnswerState.Normal;

        public AnswerBlock(string text, Lane lane, bool isCorrect,
                           GamePoint position, double width, double height)
            : base(text, position, width, height)
        {
            Lane = lane;
            IsCorrect = isCorrect;
        }
        public int Number { get; }

        public AnswerBlock(string text, int number, Lane lane, bool isCorrect,
                           GamePoint position, double width, double height)
            : base(text, position, width, height)
        {
            Number = number;
            Lane = lane;
            IsCorrect = isCorrect;
        }
    }
}
