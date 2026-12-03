using System;
using System.Collections.Generic;

namespace dRz.Abstractions.Logger
{
    /// <summary>
    ///  Предоставляет методы для последовательного построения и записи событий журнала.
    /// </summary>
    public interface ILogEventBuilder
    {
        #region Public Methods

        /// <summary>
        /// Завершает построение события и передаёт его зарегистрированным получателям журнала.
        /// </summary>
        void Log();

        /// <summary>Добавляет исключение к формируемому событию журнала.</summary>
        /// <param name="exception">Исключение для добавления.</param>
        /// <returns>Текущий построитель для продолжения формирования события.</returns>
        ILogEventBuilder Exception(Exception exception);

        /// <summary>Задаёт текст сообщения для формируемого события журнала.</summary>
        /// <param name="message">Текст сообщения.</param>
        /// <returns>Текущий построитель для продолжения формирования события.</returns>
        ILogEventBuilder Message(string message);

        /// <summary>Добавляет к событию набор свойств.</summary>
        /// <param name="properties">Пары имён и значений свойств.</param>
        /// <returns>Текущий построитель для продолжения формирования события.</returns>
        ILogEventBuilder Properties(IEnumerable<KeyValuePair<string, object>> properties);

        /// <summary>Добавляет к событию свойство с указанным именем и значением.</summary>
        /// <param name="name">Имя свойства.</param>
        /// <param name="value">Значение свойства.</param>
        /// <returns>Текущий построитель для продолжения формирования события.</returns>
        ILogEventBuilder Property(string name, object value);

        #endregion Public Methods
    }
}