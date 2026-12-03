using System.Runtime.CompilerServices;

namespace dRz.Abstractions.Services.Message
{
    /// <summary>Сервис интерактивных сообщений.</summary>
    public interface IMessagePromptService
    {
        /// <summary>Запрашивает у пользователя подтверждение действия с вариантами «Да» и «Нет».</summary>
        /// <param name="message">Текст сообщения.</param>
        /// <param name="title">Необязательное название компонента, сформировавшего сообщение.</param>
        /// <param name="caller">Имя вызывающего метода для диагностики; по умолчанию подставляется компилятором.</param>
        /// <returns>Выбранный пользователем вариант.</returns>
        MessageResult AskYesNo(string message, string title = "", [CallerMemberName] string? caller = null);

        /// <summary>Запрашивает у пользователя подтверждение действия или отмену.</summary>
        /// <param name="message">Текст сообщения.</param>
        /// <param name="title">Необязательный заголовок сообщения.</param>
        /// <param name="caller">Имя вызывающего метода для диагностики; по умолчанию подставляется компилятором.</param>
        /// <returns>Выбранный пользователем вариант.</returns>
        MessageResult AskOkCancel(string message, string title = "", [CallerMemberName] string? caller = null);

        /// <summary>Запрашивает у пользователя повтор действия или отмену.</summary>
        /// <param name="message">Текст сообщения.</param>
        /// <param name="title">Необязательный заголовок сообщения.</param>
        /// <param name="caller">Имя вызывающего метода для диагностики; по умолчанию подставляется компилятором.</param>
        /// <returns>Выбранный пользователем вариант.</returns>
        MessageResult AskRetryCancel(string message, string title = "", [CallerMemberName] string? caller = null);

        /// <summary>Запрашивает у пользователя выбор «Да», «Нет» или «Отмена».</summary>
        /// <param name="message">Текст сообщения.</param>
        /// <param name="title">Необязательный заголовок сообщения.</param>
        /// <param name="caller">Имя вызывающего метода для диагностики; по умолчанию подставляется компилятором.</param>
        /// <returns>Выбранный пользователем вариант.</returns>
        MessageResult AskYesNoCancel(string message, string title = "", [CallerMemberName] string? caller = null);

        /// <summary>Запрашивает у пользователя выбор «Прервать», «Повторить» или «Пропустить».</summary>
        /// <param name="message">Текст сообщения.</param>
        /// <param name="title">Необязательный заголовок сообщения.</param>
        /// <param name="caller">Имя вызывающего метода для диагностики; по умолчанию подставляется компилятором.</param>
        /// <returns>Выбранный пользователем вариант.</returns>
        MessageResult AskAbortRetryIgnore(string message, string title = "", [CallerMemberName] string? caller = null);
    }
}