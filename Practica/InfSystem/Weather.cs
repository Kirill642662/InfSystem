using System;


namespace InfSystem
{
    /// <summary>
    /// Базовый класс погодной записи. Хранит тип, дату, место наблюдения и температуру,
    /// разбирает строку формата «Тип Дата Место Температура».
    /// </summary>
    public class Weather
    {
        public DateTime Date { get; set; }
        public string Place { get; set; }
        public decimal TemperatureValue { get; set; }
        public string Type {  get; set; }


        /// <summary>
        /// Разбирает входную строку и заполняет поля записи.
        /// При пустой строке или недостатке параметров выбрасывает NonCorrectFormatException.
        /// </summary>
        /// <param name="text">Строка формата «Тип Дата Место Температура [Значение]».</param>
        public virtual void FromStr(string text)
        {
            if (string.IsNullOrEmpty(text))
                throw new NonCorrectFormatException("Пустая строка");

            string[] entry = text.Trim().Split(' ');
            if (entry.Length < 4)
                throw new NonCorrectFormatException("Нужно минимум 4 параметра");

            Type = entry[0];
            Date = ParseDate(entry[1]);
            Place = entry[2];
            TemperatureValue = ParseNumber(entry[3], "температура");
        }

        /// <summary>
        /// Преобразует строку в дату; при неудаче выбрасывает NonCorrectFormatException.
        /// </summary>
        /// <param name="date">Строка с датой.</param>
        /// <returns>Распознанная дата.</returns>
        public static DateTime ParseDate(string date)
        {
            if (DateTime.TryParse(date, out var result))
                return result;
            throw new NonCorrectFormatException("Неверная дата");
        }


        /// <summary>
        /// Преобразует строку в число; при неудаче выбрасывает NonCorrectFormatException.
        /// </summary>
        /// <param name="num">Строка с числом.</param>
        /// <param name="type">Название величины для сообщения об ошибке.</param>
        /// <returns>Распознанное число.</returns>
        public static decimal ParseNumber(string num, string type)

        {
            if (decimal.TryParse(num, out var result)) return result;
            throw new NonCorrectFormatException($"Неверное число {type}");
        }

        public override string ToString()
        {
            return $"{Type}, {Date:yyyy:MM:dd}, {Place}, {TemperatureValue}";
        }
    }
}
