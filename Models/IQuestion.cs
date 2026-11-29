namespace qwiz
{
    /// <summary>
    /// Контракт вопроса. Движок игры работает только с этим интерфейсом
    /// и не знает, какой именно у вопроса тип (обычный или на скорость).
    /// </summary>
    public interface IQuestion
    {
        /// <summary>Тип вопроса для JSON: "standard" или "speed".</summary>
        string Kind { get; }

        string Text { get; }

        /// <summary>Ровно три варианта ответа.</summary>
        IReadOnlyList<string> Answers { get; }

        /// <summary>Индекс правильного ответа, 0..2.</summary>
        int CorrectIndex { get; }

        /// <summary>Время (сек), за которое блок с вопросом доходит до курицы.</summary>
        int Time { get; }

        /// <summary>Сколько очков даёт верный ответ.</summary>
        int Points { get; }

        bool IsCorrect(int answerIndex);
    }
}
