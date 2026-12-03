using System;
using System.Collections.Generic;
using System.Reflection;

namespace dRz.Abstractions.Infrastructure
{
    /// <summary>Предоставляет сведения о сборке аддона: идентификации, версиях, метаданных и расположении.</summary>
    public interface IAddOnInfo : IStringConvertible
    {
        /// <summary>Возвращает каталог общих данных компании.</summary>
        /// <value>Каталог для данных, общих для всех продуктов компании.</value>
        string CompanyDataDirectory { get; }

        /// <summary>Возвращает каталог данных текущего продукта.</summary>
        /// <value>Каталог для данных, относящихся к текущему продукту.</value>
        string ProductDataDirectory { get; }

        /// <summary>Возвращает название компании — разработчика сборки.</summary>
        /// <value>Значение <see cref="AssemblyCompanyAttribute"/>; конкретное значение по умолчанию зависит от реализации.</value>
        string Company { get; }

        /// <summary>Возвращает товарный знак, указанный для сборки.</summary>
        /// <value>Значение <see cref="AssemblyTrademarkAttribute"/>; конкретное значение по умолчанию зависит от реализации.</value>
        string Trademark { get; }

        /// <summary>Возвращает каталог, используемый как корневой каталог аддона для операций с пакетом.</summary>
        /// <value>Каталог пакета, если его расположение распознано реализацией; в противном случае — каталог сборки.</value>
        string PackageDirectory { get; }

        /// <summary>Возвращает имя файла пакета аддона.</summary>
        /// <value>Имя файла пакета аддона.</value>
        string? PackageFileName { get; }

        /// <summary>Определяет, найден ли файл пакета для аддона.</summary>
        /// <value><see langword="true"/>, если файл пакета найден; иначе <see langword="false"/>.</value>
        bool HasPackage { get; }

        /// <summary>Определяет, подтверждено ли размещение аддона в каталоге продукта.</summary>
        /// <value><see langword="true"/>, если найденный файл пакета находится непосредственно в родительском каталоге сборки, а имя этого каталога начинается с имени продукта; иначе <see langword="false"/>.</value>
        bool IsProductDirectory { get; }

        /// <summary>Определяет, подтверждено ли локальное расположение основной сборки аддона.</summary>
        /// <value><see langword="true"/>, если расположение достоверно определено как локальное; <see langword="false"/>, если путь сетевой или тип расположения не удалось определить.</value>
        bool IsNotNetworkPath { get; }

        /// <summary>Возвращает полное имя сборки, сформированное средой выполнения.</summary>
        /// <value>Полное имя сборки, включая имя, версию, культуру и сведения о подписи, если они доступны.</value>
        string AssembleFullName { get; }

        /// <summary>Возвращает каталог, содержащий файл сборки.</summary>
        /// <value>Полный путь к каталогу сборки либо пустая строка, если путь к сборке недоступен.</value>
        string AssemblyDirectory { get; }

        /// <summary>Возвращает полный путь к сборке.</summary>
        /// <value>Полный путь к сборке.</value>
        string AssemblyPath { get; }

        /// <summary>Возвращает версию сборки, загруженной в текущий процесс.</summary>
        /// <value>Версия из идентификатора загруженной сборки.</value>
        Version RunningVersion { get; }

        /// <summary>Возвращает версию сборки, записанной в файле по пути <see cref="AssemblyPath"/>.</summary>
        /// <value>Версия файла; может отличаться от <see cref="RunningVersion"/>, если файл был заменён после загрузки сборки в процесс.</value>
        Version InstalledVersion { get; }

        /// <summary>Возвращает оценочную дату и время сборки.</summary>
        /// <value>Дата определяется по компонентам версии, времени изменения файла сборки или текущему времени UTC, если другие сведения недоступны.</value>
        DateTime BuildDate { get; }

        /// <summary>Возвращает сведения об авторских правах на сборку.</summary>
        /// <value>Значение атрибута <see cref="AssemblyCopyrightAttribute"/> либо значение по умолчанию, определённое реализацией.</value>
        string Copyright { get; }

        /// <summary>Возвращает контактный адрес электронной почты из метаданных сборки.</summary>
        /// <value>Значение метаданных <c>ContactEmail</c> либо пустая строка, если оно не задано.</value>
        string ContactEmail { get; }

        /// <summary>Возвращает адрес электронной почты службы поддержки из метаданных сборки.</summary>
        /// <value>Значение метаданных <c>SupportEmail</c> либо пустая строка, если оно не задано.</value>
        string SupportEmail { get; }

        /// <summary>Возвращает адрес электронной почты поставщика из метаданных сборки.</summary>
        /// <value>Значение метаданных <c>VendorEmail</c> либо пустая строка, если оно не задано.</value>
        string VendorEmail { get; }

        /// <summary>Возвращает описание сборки.</summary>
        /// <value>Значение <see cref="AssemblyDescriptionAttribute"/>; если атрибут отсутствует, конкретное значение по умолчанию зависит от реализации.</value>
        string Description { get; }

        /// <summary>Возвращает имя файла сборки без расширения.</summary>
        /// <value>Имя файла сборки без расширения.</value>
        string FileName { get; }

        /// <summary>Возвращает значение атрибута <see cref="AssemblyFileVersionAttribute"/>.</summary>
        /// <value>Версия файла сборки либо значение по умолчанию, определённое реализацией.</value>
        string FileVersion { get; }

        /// <summary>Возвращает значение атрибута <see cref="AssemblyInformationalVersionAttribute"/>.</summary>
        /// <value>Информационная версия сборки либо значение по умолчанию, определённое реализацией.</value>
        string InformationalVersion { get; }

        /// <summary>Определяет, была ли дата сборки вычислена по компонентам версии сборки.</summary>
        /// <value><see langword="true"/>, если дата получена из версии; иначе <see langword="false"/>.</value>
        bool IsAutoVersion { get; }

        /// <summary>Возвращает идентификатор лицензируемого продукта из метаданных сборки.</summary>
        /// <value>Значение метаданных <c>LicenseProduct</c>; поведение при отсутствии метаданных определяется реализацией.</value>
        string LicenseProduct { get; }

        /// <summary>Возвращает название продукта, указанное для сборки.</summary>
        /// <value>Значение <see cref="AssemblyProductAttribute"/> либо резервное значение, определённое реализацией.</value>
        string Product { get; }

        /// <summary>Возвращает идентификатор семейства продукта в контексте CAD-хоста.</summary>
        /// <remarks>Используется для различения вариантов продукта, предназначенных для разных CAD-хостов. Источник значения и значение по умолчанию определяются реализацией.</remarks>
        string ProductFamily { get; }//

        /// <summary>Возвращает заголовок сборки.</summary>
        /// <value>Значение <see cref="AssemblyTitleAttribute"/> либо резервное значение, определённое реализацией.</value>
        string ProductTitle { get; }

        /// <summary>Возвращает краткий заголовок продукта с версией.</summary>
        /// <value>Строка, сформированная из заголовка продукта и компонентов версии сборки.</value>
        string ProductTitlePrefix { get; }

        /// <summary>Возвращает URL репозитория проекта.</summary>
        /// <value>URL, полученный из метаданных сборки либо сформированный реализацией по умолчанию.</value>
        string RepositoryUrl { get; }

        /// <summary>Возвращает семейство CAD-хоста, для которого предназначена сборка.</summary>
        /// <value>Значение метаданных <c>HostFamily</c> либо пустая строка, если оно не задано.</value>
        string HostFamily { get; }

        /// <summary>Возвращает короткий код CAD-хоста.</summary>
        /// <value>Значение метаданных <c>HostCode</c> либо пустая строка, если оно не задано.</value>
        string HostCode { get; }

        /// <summary>
        /// Все доступные ключи метаданных.
        /// </summary>
        IEnumerable<string> MetadataKeys { get; }

        /// <summary>
        /// Все пары ключ-значение метаданных.
        /// Используется для диагностики и вывода информации.
        /// </summary>
        IEnumerable<KeyValuePair<string, string>> MetadataItems { get; }

        /// <summary>Получает значение метаданных сборки по указанному ключу.</summary>
        /// <param name="key">Ключ метаданных.</param>
        /// <returns>Значение метаданных или <see langword="null"/>, если ключ отсутствует.</returns>
        string? GetMetadata(string key);

        /// <summary>Получает значение метаданных сборки по указанному ключу или возвращает значение по умолчанию.</summary>
        /// <param name="key">Ключ метаданных.</param>
        /// <param name="defaultValue">Значение, возвращаемое, если ключ отсутствует.</param>
        /// <returns>Найденное значение или <paramref name="defaultValue"/>.</returns>
        string GetMetadata(string key, string defaultValue);

        /// <summary>Пытается получить значение метаданных сборки по указанному ключу.</summary>
        /// <param name="key">Ключ метаданных.</param>
        /// <param name="value">При успехе содержит найденное значение; иначе <see langword="null"/>.</param>
        /// <returns><see langword="true"/>, если ключ найден; иначе <see langword="false"/>.</returns>
        bool TryGetMetadata(string key, out string? value);
    }
}