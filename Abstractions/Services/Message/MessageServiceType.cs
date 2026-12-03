namespace dRz.Abstractions.Services.Message
{
    /// <summary>
    /// Определяет способ отображения пользовательских сообщений.
    /// </summary>
    public enum MessageServiceType
    {
        /// <summary>Выбирает командную строку при наличии активного документа, иначе — окно.</summary>
        Default,

        /// <summary>Выводит сообщения в командную строку.</summary>
        CommandLine,

        /// <summary>Выводит сообщения в окнах.</summary>
        Window,

        /// <summary>Выводит сообщения через механизм уведомлений MultiCAD.</summary>
        McNotifi
    }
}