using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ScreenSaver.Models;

namespace ScreenSaver.Services
{
    /// <summary>
    /// Сервис по работе со снежинками
    /// </summary>
    internal class SnowfallService
    {
        private readonly List<Snowflake> _snowflakes;

        /// <summary>
        /// Инициализировать новый экземпляр
        /// </summary>
        public SnowfallService(Image snowflakeImage, int formWidth, int formHeight, int snowflakeCount)
        {
            var random = new Random();
            _snowflakes = new List<Snowflake>();
            for (int i = 0; i < snowflakeCount; i++)
                _snowflakes.Add(new Snowflake(snowflakeImage, formWidth, formHeight, random));
        }

        /// <summary>
        /// Обновить состояние снежинки
        /// </summary>
        public void Update() => _snowflakes.ForEach(s => s.Update());

        /// <summary>
        /// Нарисовать снежинку
        /// </summary>
        /// <param name="g"></param>
        public void Draw(Graphics g) => _snowflakes.ForEach(s => s.Draw(g));
    }
}
