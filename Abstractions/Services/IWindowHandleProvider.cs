using System;

namespace dRz.Abstractions.Services
{
    /// <summary>Предоставляет дескриптор окна CAD-хоста.</summary>
    public interface IWindowHandleProvider
    {
        #region Public Properties

        /// <summary>Возвращает дескриптор окна CAD-хоста.</summary>
        IntPtr Handle { get; }

        #endregion Public Properties
    }
}