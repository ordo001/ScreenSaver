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
        private readonly Image background;
        private readonly SnowfallService snowfall;

        /// <summary>
        /// Инициализировать новый экземпляр
        /// </summary>
        public RenderService(Image background, SnowfallService snowfall)
        {
            this.background = background;
            this.snowfall = snowfall;
        }

        /// <summary>
        /// Отрисовать снежинки
        /// </summary>
        public void Render(Graphics g, int width, int height)
        {
            g.DrawImage(background, new Rectangle(0, 0, width, height));
            snowfall.Draw(g);
        }
    }
}
