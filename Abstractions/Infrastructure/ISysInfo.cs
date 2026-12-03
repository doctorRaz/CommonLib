using System;

namespace dRz.Abstractions.Infrastructure
{
    /// <summary>Предоставляет сведения об операционной системе и оборудовании компьютера.</summary>
    public interface ISysInfo : IStringConvertible
    {
        #region Public Properties

        /// <summary>Возвращает разрядность операционной системы.</summary>
        /// <value>Строка <c>X64</c> или <c>X32</c>.</value>
        string Architecture { get; }

        /// <summary>Возвращает идентификатор сборки Windows.</summary>
        /// <value>Значение из реестра Windows или значение по умолчанию.</value>
        string BuildLab { get; }

        /// <summary>Возвращает отображаемую версию Windows.</summary>
        /// <value>Отображаемая версия либо значение по умолчанию.</value>
        string DisplayVersion { get; }

        /// <summary>Возвращает идентификатор редакции Windows.</summary>
        /// <value>Идентификатор редакции либо значение по умолчанию.</value>
        string EditionId { get; }

        /// <summary>Возвращает сведения об обнаруженных графических адаптерах.</summary>
        /// <value>Текстовое описание адаптеров либо значение по умолчанию, если сведения недоступны.</value>
        string GpuInfo { get; }

        /// <summary>Возвращает тип установки Windows.</summary>
        /// <value>Например, клиентская или серверная установка.</value>
        string InstallationType { get; }

        /// <summary>Указывает, что сведения получены только из среды выполнения, без уточнения по реестру Windows.</summary>
        /// <value>
        ///   <see langword="true"/>, если использованы только базовые сведения среды выполнения; иначе <see langword="false"/>.
        /// </value>
        bool IsFallback { get; }

        /// <summary>Возвращает версию операционной системы, включая номер сборки и ревизию.</summary>
        /// <value>Версия операционной системы.</value>
        Version OsVersion { get; }

        /// <summary>Возвращает название процессора.</summary>
        /// <value>Название процессора либо значение по умолчанию, если сведения недоступны.</value>
        string ProcessorName { get; }

        /// <summary>Возвращает название операционной системы.</summary>
        /// <value>Название продукта Windows.</value>
        string ProductName { get; }

        /// <summary>Возвращает общий объём оперативной памяти в гигабайтах.</summary>
        /// <value>Объём памяти в текстовом формате.</value>
        string RamTotalGb { get; }

        /// <summary>Возвращает версию операционной системы в виде строки.</summary>
        /// <value>Строковое представление свойства <see cref="OsVersion"/>.</value>
        string VersionString { get; }

        #endregion Public Properties
    }
}