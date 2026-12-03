using System;
using System.Collections.Generic;
using System.Reflection;

namespace dRz.Abstractions.Infrastructure
{
    /// <summary>
    /// Глобальный реестр сведений о загруженных сборках аддонов.
    /// Записи индексируются полными путями к файлам сборок.
    /// Доступ к реестру следует получать через контейнер зависимостей.
    /// </summary>
    public interface IAddOnInfoRegistry
    {
        #region Public Methods

        /// <summary>
        /// Возвращает пути к сборкам всех зарегистрированных аддонов.
        /// </summary>
        ICollection<string> GetKeys();

        // изменение вне контейнера только для тестов
#if DEBUG1
        /// <summary>
        /// Возвращает сведения об указанной сборке или регистрирует их.
        /// </summary>
        /// <param name="assembly">Сборка, для которой требуются сведения.</param>
        /// <returns>Существующие или вновь зарегистрированные сведения о сборке.</returns>
        IAddOnInfo GetOrAdd(Assembly assembly);

        /// <summary>Возвращает информацию об аддоне для сборки указанного типа или регистрирует её.</summary>
        /// <typeparam name="T">Тип из сборки аддона.</typeparam>
        /// <returns>Информация об аддоне.</returns>
        IAddOnInfo GetOrAdd<T>();

        /// <summary>Возвращает информацию об аддоне для сборки указанного типа или регистрирует её.</summary>
        /// <param name="type">Тип из сборки аддона.</param>
        /// <returns>Информация об аддоне.</returns>
        IAddOnInfo GetOrAdd(Type type);

#endif

        /// <summary>Возвращает сведения обо всех зарегистрированных сборках.</summary>
        /// <returns>Коллекция сведений о зарегистрированных сборках.</returns>
        IReadOnlyCollection<IAddOnInfo> GetValues();

        /// <summary>
        /// Пытается получить информацию об аддоне для указанной сборки.
        /// </summary>
        /// <param name="assembly">Сборка аддона.</param>
        /// <param name="info">При успешном выполнении содержит информацию об аддоне; иначе <see langword="null"/>.</param>
        /// <returns><see langword="true"/>, если информация найдена; иначе <see langword="false"/>.</returns>
        bool TryGet(Assembly assembly, out IAddOnInfo? info);

        /// <summary>Пытается получить сведения о сборке, содержащей тип <typeparamref name="T"/>.</summary>
        /// <typeparam name="T">
        /// Тип, определяющий сборку, для которой требуется получить информацию.
        /// </typeparam>
        /// <param name="info">
        /// При успехе содержит сведения о сборке; иначе <see langword="null"/>.
        /// </param>
        /// <returns>
        /// <see langword="true"/>, если информация найдена; иначе <see langword="false"/>.
        /// </returns>
        bool TryGet<T>(out IAddOnInfo? info);

        /// <summary>Пытается получить сведения о сборке, содержащей указанный тип.</summary>
        /// <param name="type">
        /// Тип, определяющий сборку для поиска.
        /// </param>
        /// <param name="info">
        /// При успехе содержит сведения о сборке; иначе <see langword="null"/>.
        /// </param>
        /// <returns>
        /// <see langword="true"/>, если информация найдена; иначе <see langword="false"/>.
        /// </returns>
        bool TryGet(Type type, out IAddOnInfo? info);

        /// <summary>Возвращает количество зарегистрированных аддонов.</summary>
        /// <value>Количество записей в реестре.</value>
        int Count { get; }

        #endregion Public Methods
    }
}