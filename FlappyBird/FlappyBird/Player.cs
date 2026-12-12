using System;

namespace FlappyBird
{
    /// <summary>
    /// Класс, описывающий игрока (птичку) и его физику.
    /// </summary>
    public class Player
    {
        /// <summary>
        /// Текущая скорость птички по вертикали. 
        /// Отрицательные значения означают движение вверх, положительные — вниз.
        /// </summary>
        public int Velocity { get; set; } = 0;

        /// <summary>
        /// Сила гравитации, которая постоянно тянет птичку вниз.
        /// </summary>
        public int Gravity { get; set; } = 1;

        /// <summary>
        /// Импульс, который придается птичке при нажатии на пробел (прыжок).
        /// </summary>
        public int JumpSpeed { get; set; } = -9;

        /// <summary>
        /// Заставляет птичку совершить прыжок, задавая ей отрицательную скорость.
        /// </summary>
        public void Jump()
        {
            Velocity = JumpSpeed;
        }

        /// <summary>
        /// Обновляет физическое состояние птички. 
        /// Метод должен вызываться в игровом цикле (таймере) для применения гравитации.
        /// </summary>
        public void Update()
        {
            Velocity += Gravity;
        }
    }
}
