namespace dRz.Abstractions.Infrastructure
{
    /// <summary>Предоставляет методы для строкового представления объекта.</summary>
    public interface IStringConvertible
    {
        /// <summary>Возвращает подробное текстовое представление объекта.</summary>
        /// <returns>Подробное текстовое представление объекта.</returns>
        string ToLongString();

        /// <summary>Возвращает краткое текстовое представление объекта.</summary>
        /// <returns>Краткое текстовое представление объекта.</returns>
        string ToShortString();

        /// <summary>Возвращает основное текстовое представление объекта.</summary>
        /// <returns>Строка, представляющая текущий объект.</returns>
        string ToString();
    }
}