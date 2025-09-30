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
        private readonly Image _image;
        private readonly int _formWidth;
        private readonly int _formHeight;
        private readonly Random _random;

        private int _size;
        private int _fallSpeed;
        private int _appearDelay;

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
            _image = image;
            _formWidth = formWidth;
            _formHeight = formHeight;
            _random = random;
            Reset();
        }

        /// <summary>
        /// Обновить состояние снежинки
        /// </summary>
        public void Update()
        {
            if (!Active)
            {
                _appearDelay--;
                if (_appearDelay <= 0)
                    Active = true;
                return;
            }

            Y += _fallSpeed;

            if (Y > _formHeight)
                Reset();
        }

        /// <summary>
        /// Отрисовать снежинку
        /// </summary>
        public void Draw(Graphics g)
        {
            if (Active)
                g.DrawImage(_image, new Rectangle(X, Y, _size, _size));
        }

        private void Reset()
        {
            _size = _random.Next(35, 65);
            _fallSpeed = 10;

            X = _random.Next(0, _formWidth);
            Y = _random.Next(-_formHeight, 500);
            Active = false;
        }
    }
}
