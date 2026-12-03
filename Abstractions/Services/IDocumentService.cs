namespace dRz.Abstractions.Services
{
    /// <summary>Предоставляет сведения об активном документе.</summary>
    public interface IDocumentService
    {
        #region Public Properties

        /// <summary>Возвращает имя файла активного документа вместе с расширением.</summary>
        /// <exception cref="NullReferenceException">Активный документ отсутствует.</exception>
        string FileName { get; }

        /// <summary>Возвращает имя файла активного документа без расширения.</summary>
        /// <exception cref="NullReferenceException">Активный документ отсутствует.</exception>
        string FileNameNoExtension { get; }

        /// <summary>Возвращает полный путь к активному документу.</summary>
        /// <exception cref="NullReferenceException">Активный документ отсутствует.</exception>
        string FullPath { get; }

        /// <summary>Указывает, есть ли активный документ.</summary>
        bool IsActive { get; }

        #endregion Public Properties
    }
}