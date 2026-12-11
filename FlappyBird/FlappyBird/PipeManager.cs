using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FlappyBird
{
    public class PipeManager
    {
        private Random rand = new Random();

        public int Speed { get; set; } = 5;
        public int GapSize { get; set; } = 180;
        public int MinHeight { get; set; } = 50;
        public int MaxHeight { get; set; } = 150;

        // Этот метод двигает трубы и возвращает их обратно, если они ушли за экран
        public void MovePipes(PictureBox upPipe, PictureBox downPipe)
        {
            upPipe.Left -= Speed;
            downPipe.Left -= Speed;

            if (upPipe.Left < -80)
            {
                int randomHeight = rand.Next(MinHeight, MaxHeight);

                upPipe.Left = 800;
                upPipe.Top = randomHeight;

                downPipe.Left = 800;
                downPipe.Top = randomHeight + GapSize;
            }
        }

        // Метод для проверки столкновения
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