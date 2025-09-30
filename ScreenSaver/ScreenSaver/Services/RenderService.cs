using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScreenSaver.Services
{
    /// <summary>
    /// Сервис по отрисовке снежинок
    /// </summary>
    internal class RenderService
    {
        private readonly Image _background;
        private readonly SnowfallService _snowfall;

        /// <summary>
        /// Инициализировать новый экземпляр
        /// </summary>
        public RenderService(Image background, SnowfallService snowfall)
        {
            _background = background;
            _snowfall = snowfall;
        }

        /// <summary>
        /// Отрисовать снежинки
        /// </summary>
        public void Render(Graphics g, int width, int height)
        {
            g.DrawImage(_background, new Rectangle(0, 0, width, height));
            _snowfall.Draw(g);
        }
    }
}
