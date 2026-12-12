using System;
using System.Drawing;
using System.Windows.Forms;

namespace FlappyBird
{
    /// <summary>
    /// Класс, управляющий трубами. Отвечает за их движение, позиционирование и проверку столкновений.
    /// </summary>
    public class PipeManager
    {
        /// <summary>
        /// Генератор случайных чисел для определения высоты проема.
        /// </summary>
        private Random rand = new Random();

        /// <summary>
        /// Скорость, с которой трубы двигаются влево.
        /// </summary>
        public int Speed { get; set; } = 5;

        /// <summary>
        /// Размер проема (расстояние) между верхней и нижней трубой.
        /// </summary>
        public int GapSize { get; set; } = 150;

        /// <summary>
        /// Минимально возможная высота проема от верхнего края экрана.
        /// </summary>
        public int MinHeight { get; set; } = 50;

        /// <summary>
        /// Максимально возможная высота проема от верхнего края экрана.
        /// </summary>
        public int MaxHeight { get; set; } = 150;

        /// <summary>
        /// Двигает пару труб влево. Если труба уходит за левый край экрана, 
        /// она возвращается вправо со случайной высотой.
        /// </summary>
        /// <param name="upPipe">Элемент управления PictureBox для верхней трубы.</param>
        /// <param name="downPipe">Элемент управления PictureBox для нижней трубы.</param>
        public void MovePipes(PictureBox upPipe, PictureBox downPipe)
        {
            upPipe.Left -= Speed;
            downPipe.Left -= Speed;

            // Если труба ушла за левый край, возвращаем её вправо
            if (upPipe.Left < -80)
            {
                int randomHeight = rand.Next(MinHeight, MaxHeight);

                upPipe.Left = 800;
                upPipe.Top = 0;
                upPipe.Height = randomHeight;

                downPipe.Left = 800;
                downPipe.Top = randomHeight + GapSize;
                downPipe.Height = 400 - (randomHeight + GapSize);
            }
        }

        /// <summary>
        /// Проверяет, столкнулась ли птичка с какой-либо из труб.
        /// </summary>
        /// <param name="bird">PictureBox птички.</param>
        /// <param name="pipes">Массив всех PictureBox труб на экране.</param>
        /// <returns>Возвращает true, если есть столкновение, иначе false.</returns>
        public bool CheckCollision(PictureBox bird, PictureBox[] pipes)
        {
            foreach (var pipe in pipes)
            {
                if (bird.Bounds.IntersectsWith(pipe.Bounds))
                    return true;
            }
            return false;
        }
    }
}