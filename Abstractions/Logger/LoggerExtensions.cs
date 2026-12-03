using System;
using System.Runtime.CompilerServices;

namespace dRz.Abstractions.Logger
{
    /// <summary>
    /// Дополнительные методы логирования с указанием вызывающего метода и строки.<br/>
    ///  [{memberName}:{line}] {message}
    /// </summary>
    public static class LoggerExtensions
    {
        /// <summary>Записывает сообщение уровня отладки с указанием места вызова.</summary>
        /// <param name="logger">Регистратор сообщений.</param>
        /// <param name="message">Текст сообщения.</param>
        /// <param name="memberName">Имя вызывающего метода или члена; по умолчанию подставляется компилятором.</param>
        /// <param name="line">Номер строки вызова; по умолчанию подставляется компилятором.</param>
        public static void DebugCaller(
                        this IDrzLogger logger,
                        string message,
                        [CallerMemberName] string memberName = "",
                        [CallerLineNumber] int line = 0)
        {
            logger.Debug(FormatCaller(message, memberName, line));
        }

        /// <summary>Записывает сообщение трассировочного уровня с указанием места вызова.</summary>
        /// <param name="logger">Регистратор сообщений.</param>
        /// <param name="message">Текст сообщения.</param>
        /// <param name="memberName">Имя вызывающего метода или члена; по умолчанию подставляется компилятором.</param>
        /// <param name="line">Номер строки вызова; по умолчанию подставляется компилятором.</param>
        public static void TraceCaller(
                        this IDrzLogger logger,
                        string message,
                        [CallerMemberName] string memberName = "",
                        [CallerLineNumber] int line = 0)
        {
            logger.Trace(FormatCaller(message, memberName, line));
        }

        /// <summary>Записывает информационное сообщение с указанием места вызова.</summary>
        /// <param name="logger">Регистратор сообщений.</param>
        /// <param name="message">Текст сообщения.</param>
        /// <param name="memberName">Имя вызывающего метода или члена; по умолчанию подставляется компилятором.</param>
        /// <param name="line">Номер строки вызова; по умолчанию подставляется компилятором.</param>
        public static void InfoCaller(
                this IDrzLogger logger,
                string message,
                [CallerMemberName] string memberName = "",
                [CallerLineNumber] int line = 0)
        {
            logger.Info(FormatCaller(message, memberName, line));
        }

        /// <summary>Записывает предупреждение с указанием места вызова.</summary>
        /// <param name="logger">Регистратор сообщений.</param>
        /// <param name="message">Текст сообщения.</param>
        /// <param name="memberName">Имя вызывающего метода или члена; по умолчанию подставляется компилятором.</param>
        /// <param name="line">Номер строки вызова; по умолчанию подставляется компилятором.</param>
        public static void WarnCaller(
                this IDrzLogger logger,
                string message,
                [CallerMemberName] string memberName = "",
                [CallerLineNumber] int line = 0)
        {
            logger.Warn(FormatCaller(message, memberName, line));
        }

        /// <summary>Записывает исключение и необязательное сообщение об ошибке с указанием места вызова.</summary>
        /// <param name="logger">Регистратор сообщений.</param>
        /// <param name="exception">Исключение для записи.</param>
        /// <param name="message">Дополнительный текст сообщения или <see langword="null"/>.</param>
        /// <param name="memberName">Имя вызывающего метода или члена; по умолчанию подставляется компилятором.</param>
        /// <param name="line">Номер строки вызова; по умолчанию подставляется компилятором.</param>
        public static void ErrorCaller(
                this IDrzLogger logger,
                Exception exception,
                string? message = null,
                [CallerMemberName] string memberName = "",
                [CallerLineNumber] int line = 0)
        {
            logger.Error(FormatCaller(message, memberName, line), exception);
        }

        /// <summary>Записывает сообщение об ошибке и необязательное исключение с указанием места вызова.</summary>
        /// <param name="logger">Регистратор сообщений.</param>
        /// <param name="message">Текст сообщения.</param>
        /// <param name="exception">Связанное с сообщением исключение или <see langword="null"/>.</param>
        /// <param name="memberName">Имя вызывающего метода или члена; по умолчанию подставляется компилятором.</param>
        /// <param name="line">Номер строки вызова; по умолчанию подставляется компилятором.</param>
        public static void ErrorCaller(
        this IDrzLogger logger,
        string message,
        Exception? exception = null,
        [CallerMemberName] string memberName = "",
        [CallerLineNumber] int line = 0)
        {
            logger.Error(FormatCaller(message, memberName, line), exception);
        }

        /// <summary>Записывает критическую ошибку в виде исключения и необязательного сообщения с указанием места вызова.</summary>
        /// <param name="logger">Регистратор сообщений.</param>
        /// <param name="exception">Исключение для записи.</param>
        /// <param name="message">Дополнительный текст сообщения или <see langword="null"/>.</param>
        /// <param name="memberName">Имя вызывающего метода или члена; по умолчанию подставляется компилятором.</param>
        /// <param name="line">Номер строки вызова; по умолчанию подставляется компилятором.</param>
        public static void FatalCaller(
        this IDrzLogger logger,
        Exception exception,
        string? message = null,
        [CallerMemberName] string memberName = "",
        [CallerLineNumber] int line = 0)
        {
            logger.Fatal(FormatCaller(message, memberName, line), exception);
        }

        /// <summary>Записывает сообщение о критической ошибке и необязательное исключение с указанием места вызова.</summary>
        /// <param name="logger">Регистратор сообщений.</param>
        /// <param name="message">Текст сообщения.</param>
        /// <param name="exception">Связанное с сообщением исключение или <see langword="null"/>.</param>
        /// <param name="memberName">Имя вызывающего метода или члена; по умолчанию подставляется компилятором.</param>
        /// <param name="line">Номер строки вызова; по умолчанию подставляется компилятором.</param>
        public static void FatalCaller(
        this IDrzLogger logger,
        string message,
        Exception? exception = null,
        [CallerMemberName] string memberName = "",
        [CallerLineNumber] int line = 0)
        {
            logger.Fatal(FormatCaller(message, memberName, line), exception);
        }

        /// <summary>Формирует сообщение с префиксом, содержащим сведения о месте вызова.</summary>
        /// <param name="message">Текст сообщения или <see langword="null"/>.</param>
        /// <param name="memberName">Имя вызывающего метода или члена.</param>
        /// <param name="line">Номер строки вызова.</param>
        /// <returns>Сообщение с префиксом в формате <c>[имя:строка]</c>.</returns>
        internal static string FormatCaller(
                                string? message,
                                string memberName,
                                int line)
        {
            string prefix = $"[{memberName}:{line}]";

            return string.IsNullOrEmpty(message)
                ? prefix
                : $"{prefix} {message}";
        }
    }
}