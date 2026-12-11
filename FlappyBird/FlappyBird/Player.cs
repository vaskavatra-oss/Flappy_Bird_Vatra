using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlappyBird
{
    public class Player
    {
        public int Velocity { get; set; } = 0;
        public int Gravity { get; set; } = 1;
        public int JumpSpeed { get; set; } = -9;

        public void Jump()
        {
            Velocity = JumpSpeed;
        }

        public void Update()
        {
            Velocity += Gravity;
        }
    }
}