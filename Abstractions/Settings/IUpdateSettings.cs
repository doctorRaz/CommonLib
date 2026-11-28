using dRz.Abstractions.Updater;
using System;

namespace dRz.Abstractions.Settings
{
    /// <summary>
    /// Настройки и состояние обновления аддона.
    /// </summary>
    public interface IUpdateSettings
    {
        /// <summary>
        /// Режим проверки и установки необязательных обновлений.
        /// </summary>
        UpdateMode Mode { get; set; }

        /// <summary>
        /// Интервал между автоматическими проверками обновлений в днях. Допустимый диапазон — от 1 до 30.
        /// </summary>
        int UpdateCheckIntervalDays { get; set; }

        /// <summary>
        /// Время последней проверки или попытки обновления в UTC.
        /// Обновляется для всех результатов, кроме <see cref="UpdateResult.Failed"/> и
        /// <see cref="UpdateResult.Cancelled"/>. В частности, результат
        /// <see cref="UpdateResult.NetworkPath"/> также обновляет это значение.
        /// </summary>
        DateTime? LastCheck { get; set; }

        /// <summary>
        /// Результат последней проверки или попытки обновления.
        /// </summary>
        UpdateResult? LastResult { get; set; }
    }
}