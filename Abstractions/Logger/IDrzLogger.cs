using System;

namespace dRz.Abstractions.Logger
{
    /// <summary>Предоставляет методы и построители событий для записи сообщений разных уровней.</summary>
    public interface IDrzLogger
    {
        #region Public Properties

        /// <summary>Возвращает значение, указывающее, включено ли логирование уровня отладки.</summary>
        /// <value><see langword="true"/>, если логирование уровня отладки включено; иначе — <see langword="false"/>.</value>
        bool IsDebugEnabled { get; }

        /// <summary>Возвращает значение, указывающее, включено ли логирование ошибок.</summary>
        /// <value><see langword="true"/>, если логирование ошибок включено; иначе — <see langword="false"/>.</value>
        bool IsErrorEnabled { get; }

        /// <summary>Возвращает значение, указывающее, включено ли логирование критических ошибок.</summary>
        /// <value><see langword="true"/>, если логирование критических ошибок включено; иначе — <see langword="false"/>.</value>
        bool IsFatalEnabled { get; }

        /// <summary>Возвращает значение, указывающее, включено ли информационное логирование.</summary>
        /// <value><see langword="true"/>, если информационное логирование включено; иначе — <see langword="false"/>.</value>
        bool IsInfoEnabled { get; }

        /// <summary>Возвращает значение, указывающее, включено ли подробное трассировочное логирование.</summary>
        /// <value><see langword="true"/>, если трассировочное логирование включено; иначе — <see langword="false"/>.</value>
        bool IsTraceEnabled { get; }

        /// <summary>Возвращает значение, указывающее, включено ли логирование предупреждений.</summary>
        /// <value><see langword="true"/>, если логирование предупреждений включено; иначе — <see langword="false"/>.</value>
        bool IsWarnEnabled { get; }

        #endregion Public Properties

        #region Public Methods

        /// <summary>Записывает сообщение уровня отладки.</summary>
        /// <param name="message">Текст сообщения.</param>
        void Debug(string message);

        /// <summary>Записывает сообщение об ошибке и, при необходимости, исключение.</summary>
        /// <param name="message">Текст сообщения.</param>
        /// <param name="exception">Связанное с сообщением исключение или <see langword="null"/>.</param>
        void Error(string message, Exception? exception = null);

        /// <summary>Записывает исключение и, при необходимости, сообщение об ошибке.</summary>
        /// <param name="exception">Исключение для записи.</param>
        /// <param name="message">Дополнительное сообщение или <see langword="null"/>.</param>
        void Error(Exception exception, string? message = null);

        /// <summary>Записывает критическую ошибку в виде исключения и, при необходимости, сообщения.</summary>
        /// <param name="exception">Исключение для записи.</param>
        /// <param name="message">Дополнительное сообщение или <see langword="null"/>.</param>
        void Fatal(Exception exception, string? message = null);

        /// <summary>Записывает сообщение о критической ошибке и, при необходимости, исключение.</summary>
        /// <param name="message">Текст сообщения.</param>
        /// <param name="exception">Связанное с сообщением исключение или <see langword="null"/>.</param>
        void Fatal(string message, Exception? exception = null);

        /// <summary>Создаёт построитель события уровня отладки.</summary>
        /// <returns>Построитель для формирования события журнала.</returns>
        ILogEventBuilder ForDebugEvent();

        /// <summary>Создаёт построитель события уровня ошибки.</summary>
        /// <returns>Построитель для формирования события журнала.</returns>
        ILogEventBuilder ForErrorEvent();

        /// <summary>Создаёт построитель события уровня критической ошибки.</summary>
        /// <returns>Построитель для формирования события журнала.</returns>
        ILogEventBuilder ForFatalEvent();

        /// <summary>Создаёт построитель информационного события.</summary>
        /// <returns>Построитель для формирования события журнала.</returns>
        ILogEventBuilder ForInfoEvent();

        /// <summary>Создаёт построитель события трассировочного уровня.</summary>
        /// <returns>Построитель для формирования события журнала.</returns>
        ILogEventBuilder ForTraceEvent();

        /// <summary>Создаёт построитель события уровня предупреждения.</summary>
        /// <returns>Построитель для формирования события журнала.</returns>
        ILogEventBuilder ForWarnEvent();

        /// <summary>Записывает информационное сообщение.</summary>
        /// <param name="message">Текст сообщения.</param>
        void Info(string message);

        /// <summary>Записывает сообщение трассировочного уровня.</summary>
        /// <param name="message">Текст сообщения.</param>
        void Trace(string message);

        /// <summary>Записывает предупреждение.</summary>
        /// <param name="message">Текст сообщения.</param>
        void Warn(string message);

        #endregion Public Methods
    }
}