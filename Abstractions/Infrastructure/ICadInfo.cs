using System;

namespace dRz.Abstractions.Infrastructure
{
    /// <summary>
    /// Предоставляет сведения о CAD-хосте, в процессе которого загружено приложение.
    /// </summary>
    public interface ICadInfo : IStringConvertible
    {
        #region Public Properties

        /// <summary>Возвращает название компании — разработчика CAD-приложения.</summary>
        /// <value>Название компании либо пустая строка, если сведения недоступны.</value>
        string CompanyName { get; }

        /// <summary>Возвращает сведения об авторских правах CAD-приложения.</summary>
        /// <value>Текст сведений об авторских правах либо пустая строка, если данные недоступны.</value>
        string Copyright { get; }

        /// <summary>Возвращает полный путь к исполняемому файлу CAD-процесса.</summary>
        /// <value>Путь к файлу либо пустая строка, если сведения недоступны.</value>
        string ExePath { get; }

        /// <summary>Возвращает описание исполняемого файла CAD-приложения.</summary>
        /// <value>Описание файла либо пустая строка, если сведения недоступны.</value>
        string FileDescription { get; }

        /// <summary>Возвращает имя исполняемого файла CAD-приложения.</summary>
        /// <value>Имя файла либо пустая строка, если сведения недоступны.</value>
        string FileName { get; }

        /// <summary>Возвращает версию исполняемого файла CAD-приложения.</summary>
        /// <value>Версия файла либо версия по умолчанию, если сведения недоступны.</value>
        Version FileVersion { get; }

        /// <summary>Возвращает разрядность процесса CAD-хоста.</summary>
        /// <value>Строка <c>X64</c> или <c>X32</c>.</value>
        string HostArchitecture { get; }

        /// <summary>Возвращает каталог установки CAD-приложения.</summary>
        /// <value>Путь к каталогу либо пустая строка, если сведения недоступны.</value>
        string InstallDirectory { get; }

        /// <summary>
        /// Указывает, является ли текущий процесс 64-разрядным.
        /// </summary>
        /// <value><see langword="true"/>, если процесс 64-разрядный; иначе <see langword="false"/>.</value>
        bool Is64BitProcess { get; }

        /// <summary>Указывает, что сведения о CAD-приложении удалось получить не полностью.</summary>
        /// <value>
        ///   <see langword="true"/>, если использованы значения по умолчанию; иначе <see langword="false"/>.
        /// </value>
        bool IsFallback { get; }

        /// <summary>Возвращает исходное имя файла из сведений о версии исполняемого файла.</summary>
        /// <value>Исходное имя файла либо пустая строка, если сведения недоступны.</value>
        string OriginalFilename { get; }

        /// <summary>Возвращает название продукта CAD-приложения.</summary>
        /// <value>Название продукта либо значение по умолчанию, если сведения недоступны.</value>
        string ProductName { get; }

        /// <summary>Возвращает версию продукта CAD-приложения.</summary>
        /// <value>Версия продукта либо версия по умолчанию, если сведения недоступны.</value>
        Version ProductVersion { get; }

        #endregion Public Properties
    }
}