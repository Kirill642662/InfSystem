using System;

namespace InfSystem
{
    /// <summary>
    /// Базовый класс всех исключений предметной области погодных данных.
    /// </summary>
    public class WeatherException : Exception
    {
        public WeatherException(string mes): base(mes) { }
    }
    /// <summary>
    /// Исключение: входные данные имеют неверный формат.
    /// </summary>
    public class NonCorrectFormatException : WeatherException
    {
        public NonCorrectFormatException(string mes) : base(mes) { }
    }
    /// <summary>
    /// Исключение: указан неизвестный тип погодной записи.
    /// </summary>
    public class UnknowWeatherTypeException : WeatherException
    {
        public UnknowWeatherTypeException(string type)
            : base($"Неизвестный тип: {type}") { }
    }
    /// <summary>
    /// Исключение: ошибка при чтении или записи файла погодных данных.
    /// </summary>
    public class WeatherFileException : WeatherException
    {
        public WeatherFileException(string mes): base (mes) { }
    }
}
