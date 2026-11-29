using System;

namespace dRz.Common.NC.CadServices
{
    /// <summary>
    /// Описывает один вариант выбора в командной строке CAD.
    /// </summary>
    public class KeywordOption
    {
        /// <summary>
        /// Создаёт вариант выбора с явно заданными глобальным и локальным именами.
        /// </summary>
        /// <param name="globalName">Глобальное имя ключевого слова, используемое CAD-хостом.</param>
        /// <param name="localName">Локализованное имя ключевого слова.</param>
        /// <param name="answer">Значение перечисления, связанное с вариантом.</param>
        /// <param name="isDefault">Указывает, является ли вариант значением по умолчанию.</param>
        /// <param name="isVisible">Указывает, отображается ли вариант в списке.</param>
        /// <param name="isEnabled">Указывает, доступен ли вариант для выбора.</param>
        public KeywordOption(string globalName,
                        string localName,
                        Enum answer,
                        bool isDefault = false,
                        bool isVisible = true,
                        bool isEnabled = true)
        {
            Answer = answer;

            GlobalName = globalName;
            LocalName = localName;
            DisplayName = localName;

            IsDefault = isDefault;
            IsVisible = isVisible;
            IsEnabled = isEnabled;
        }

        /// <summary>
        /// Создаёт вариант выбора с заданным глобальным именем и именами, полученными из значения перечисления.
        /// </summary>
        /// <param name="globalName">Глобальное имя ключевого слова, используемое CAD-хостом.</param>
        /// <param name="answer">Значение перечисления; его описание используется как локальное и отображаемое имя, если задано.</param>
        /// <param name="isDefault">Указывает, является ли вариант значением по умолчанию.</param>
        /// <param name="isVisible">Указывает, отображается ли вариант в списке.</param>
        /// <param name="isEnabled">Указывает, доступен ли вариант для выбора.</param>
        public KeywordOption(string globalName,
                        Enum answer,
                        bool isDefault = false,
                        bool isVisible = true,
                        bool isEnabled = true)
        {
            Answer = answer;

            LocalName = answer.DisplayName();
            DisplayName = answer.DisplayName();

            GlobalName = globalName;

            IsDefault = isDefault;
            IsVisible = isVisible;
            IsEnabled = isEnabled;
        }

        /// <summary>
        /// Создаёт вариант выбора, используя значение перечисления для глобального имени и его описание для отображения.
        /// </summary>
        /// <param name="answer">Значение перечисления; его описание используется как локальное и отображаемое имя, если задано.</param>
        /// <param name="isDefault">Указывает, является ли вариант значением по умолчанию.</param>
        /// <param name="isVisible">Указывает, отображается ли вариант в списке.</param>
        /// <param name="isEnabled">Указывает, доступен ли вариант для выбора.</param>
        public KeywordOption(Enum answer,
                        bool isDefault = false,
                        bool isVisible = true,
                        bool isEnabled = true)
        {
            Answer = answer;

            LocalName = answer.DisplayName();
            _displayName = answer.DisplayName();

            GlobalName = answer.ToString();

            IsDefault = isDefault;
            IsVisible = isVisible;
            IsEnabled = isEnabled;
        }

        /// <summary>
        /// Возвращает или задаёт глобальное имя ключевого слова.
        /// </summary>
        /// <value>
        /// Имя, используемое CAD-хостом для идентификации варианта.
        /// </value>
        public string GlobalName
        {
            get => _globalName;
            set => _globalName = value;
        }

        /// <summary>
        /// Возвращает или задаёт локальное имя ключевого слова.
        /// </summary>
        /// <value>
        /// Локализованное имя варианта.
        /// </value>
        public string LocalName
        {
            get => _localName;
            set => _localName = value;
        }

        /// <summary>
        /// Возвращает или задаёт отображаемое имя ключевого слова.
        /// </summary>
        /// <value>
        /// Имя, показываемое пользователю.
        /// </value>
        public string DisplayName
        {
            get => _displayName;
            set => _displayName = value;
        }

        /// <summary>
        /// Возвращает или задаёт признак того, что вариант является значением по умолчанию.
        /// </summary>
        /// <value>
        ///   <see langword="true"/>, если вариант выбран по умолчанию; иначе <see langword="false"/>.
        /// </value>
        public bool IsDefault
        {
            get => _isDefault;
            set => _isDefault = value;
        }

        /// <summary>
        /// Возвращает или задаёт признак отображения варианта пользователю.
        /// </summary>
        /// <value>
        ///   <see langword="true"/>, если вариант отображается; иначе <see langword="false"/>.
        /// </value>
        public bool IsVisible
        {
            get => _isVisible;
            set => _isVisible = value;
        }

        /// <summary>
        /// Возвращает или задаёт признак доступности варианта для выбора.
        /// </summary>
        /// <value>
        ///   <see langword="true"/>, если вариант доступен для выбора; иначе <see langword="false"/>.
        /// </value>
        public bool IsEnabled
        {
            get => _isEnabled;
            set => _isEnabled = value;
        }

        /// <summary>
        /// Возвращает или задаёт значение перечисления, связанное с вариантом.
        /// </summary>
        /// <value>
        /// Значение ответа или <see langword="null"/>, если оно не задано.
        /// </value>
        public Enum? Answer
        {
            get => _answer;
            set => _answer = value;
        }

        private Enum? _answer;

        private string _globalName = null!;
        private string _localName = null!;
        private string _displayName = null!;

        private bool _isVisible;
        private bool _isEnabled;
        private bool _isDefault;
    }
}