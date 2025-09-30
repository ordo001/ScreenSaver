using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScreenSaver.Models
{
    
    /// <summary>
    /// Модель снежинки
    /// </summary>
    internal class Snowflake
    {
        private readonly Image image;
        private readonly int formWidth;
        private readonly int formHeight;
        private readonly Random random;

        private int size;
        private int fallSpeed;
        private int appearDelay;

        /// <summary>
        /// Координата X
        /// </summary>
        public int X { get; set; }

        /// <summary>
        /// Y
        /// </summary>
        public int Y { get; set; }

        /// <summary>
        /// Состояние снежинки
        /// </summary>
        public bool Active { get; set; }

        /// <summary>
        /// Инициализировать новый экземпляр
        /// </summary>
        public Snowflake(Image image, int formWidth, int formHeight, Random random)
        {
            this.image = image;
            this.formWidth = formWidth;
            this.formHeight = formHeight;
            this.random = random;
            Reset();
        }

        /// <summary>
        /// Обновить состояние снежинки
        /// </summary>
        public void Update()
        {
            if (!Active)
            {
                appearDelay--;
                if (appearDelay <= 0)
                    Active = true;
                return;
            }

            Y += fallSpeed;

            if (Y > formHeight)
                Reset();
        }

        /// <summary>
        /// Отрисовать снежинку
        /// </summary>
        public void Draw(Graphics g)
        {
            if (Active)
                g.DrawImage(image, new Rectangle(X, Y, size, size));
        }

        private void Reset()
        {
            size = random.Next(35, 65);
            fallSpeed = 10;

            X = random.Next(0, formWidth);
            Y = random.Next(-formHeight, 500);
            Active = false;
        }
    }
}
