using dRz.Abstractions.Logger;
using dRz.Abstractions.Services.Message;
using System;
using System.IO;
using System.Text.Json;
using dRz.Abstractions;

namespace dRz.Common.NC.Services.Updater
{
    /// <summary>Передаёт результат установки обновления в следующий запуск nanoCAD.</summary>
    public static class UpdateResultMarker
    {
        private const int CurrentSchemaVersion = 1;
        private const string FileName = "UpdateResult.json";

        private sealed class MarkerData
        {
            public int SchemaVersion { get; set; }
            public string Result { get; set; } = string.Empty;
            public string PreviousVersion { get; set; } = string.Empty;
            public string NewVersion { get; set; } = string.Empty;
            public DateTime CreatedUtc { get; set; }
            public string Message { get; set; } = string.Empty;
        }

        /// <summary>Сохраняет итог установки во временный файл, а затем атомарно заменяет маркер результата.</summary>
        /// <param name="markerDirectory">Каталог хранения маркера, не затрагиваемый заменой файлов аддона.</param>
        /// <param name="result">Результат установки.</param>
        /// <param name="previousVersion">Версия аддона до обновления.</param>
        /// <param name="newVersion">Версия аддона после обновления.</param>
        /// <param name="message">Сообщение о результате для показа при следующем запуске.</param>
        /// <param name="logger">Логгер для регистрации ошибок сохранения и очистки временного файла.</param>
        public static void Write(
            string markerDirectory,
            UpdateResult result,
            string previousVersion,
            string newVersion,
            string message,
            IDrzLogger logger)
        {
            string path = Path.Combine(markerDirectory, FileName);
            string temporaryPath = path + "." + Guid.NewGuid().ToString("N") + ".tmp";

            try
            {
                Directory.CreateDirectory(markerDirectory);

                MarkerData data = new MarkerData
                {
                    SchemaVersion = CurrentSchemaVersion,
                    Result = result.ToString(),
                    PreviousVersion = previousVersion,
                    NewVersion = newVersion,
                    CreatedUtc = DateTime.UtcNow,
                    Message = message
                };

                File.WriteAllText(temporaryPath, JsonSerializer.Serialize(data));
                File.Move(temporaryPath, path, true);
            }
            catch (Exception ex)
            {
                TryLogError(logger, ex, "Не удалось сохранить результат установки обновления.");
                TryDelete(temporaryPath, logger);
            }
        }

        /// <summary>Показывает результат предыдущей установки и удаляет маркер после успешной обработки.</summary>
        /// <param name="markerDirectory">Каталог, в котором находится маркер результата.</param>
        /// <param name="message">Сервис пользовательских сообщений.</param>
        /// <param name="mcNotificatorMessageService">Сервис уведомлений MultiCAD.</param>
        /// <param name="logger">Логгер для регистрации ошибок чтения и показа маркера.</param>
        public static void ReportAndDelete(string markerDirectory,
                                           IMessageService message,
                                           IMcNotificatorMessageService mcNotificatorMessageService,
                                           IDrzLogger logger)
        {
            string path = Path.Combine(markerDirectory, FileName);
            if (!File.Exists(path))
            {
                return;
            }

            try
            {
                MarkerData? data = JsonSerializer.Deserialize<MarkerData>(File.ReadAllText(path));
                if (data is null || data.SchemaVersion != CurrentSchemaVersion ||
                    !Enum.TryParse(data.Result, out UpdateResult result))
                {
                    try { logger.Warn("Маркер результата обновления имеет неизвестный формат."); } catch { }
                    return;
                }

                string text = string.IsNullOrWhiteSpace(data.Message)
                    ? $"Результат установки обновления: {result}."
                    : data.Message;

                if (result == UpdateResult.Installed)
                {
                    mcNotificatorMessageService.InfoMessage(text,title: "Updater");
                    message.InfoMessage(text, title: "Updater");
                }
                else
                {
                    mcNotificatorMessageService.WarningMessage(text, title: "Updater");
                    message.WarningMessage(text, title: "Updater");
                }

                File.Delete(path);
            }
            catch (Exception ex)
            {
                TryLogError(logger, ex, "Не удалось прочитать или показать результат предыдущего обновления.");
            }
        }

        private static void TryLogError(IDrzLogger logger, Exception exception, string message)
        {
            try { logger.Error(exception, message); } catch { }
        }

        private static void TryDelete(string path, IDrzLogger logger)
        {
            try
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
            catch (Exception ex)
            {
                TryLogError(logger, ex, "Не удалось удалить временный файл маркера обновления.");
            }
        }
    }
}