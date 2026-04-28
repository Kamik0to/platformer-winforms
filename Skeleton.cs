using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace D_D
{
    public class Skeleton : Enemy
    {
        public Skeleton(PictureBox sprite, float startX, float startY)
            : base(sprite, startX, startY)
        {
            Health = 30;
            sprite.Size = new Size(101, 170); // ← явно задаём размер
            UpdateSprite(Properties.Resources.skeleton);
        }

        public override void Update(Form form)
        {
            ApplyGravityAndCollisions(form);
            UpdateGroundAI(form);

            // Анимация
            if (_isOnGround)
            {
                if (_walkTimer < WALK_DURATION)
                {
                    _currentWalkFrame++;
                    var img = _currentWalkFrame % 2 == 0
                        ? Properties.Resources.skeleton2
                        : Properties.Resources.skeleton3;
                    UpdateSprite(img);
                }
                else
                {
                    UpdateSprite(Properties.Resources.skeleton2);
                }
            }
            else
            {
                UpdateSprite(Properties.Resources.skeleton2);
            }
        }
    }
}
