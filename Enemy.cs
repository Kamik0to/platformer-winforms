using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace D_D
{
    public abstract class Enemy : Character
    {
        protected bool _facingRight = true;
        protected int _walkTimer = 0;
        protected const int WALK_DURATION = 60; // ~2 секунды
        protected int _currentWalkFrame = 0;

        protected Enemy(PictureBox sprite, float startX, float startY)
        {
            Sprite = sprite;
            _x = startX;
            _y = startY;
            Sprite.Left = (int)_x;
            Sprite.Top = (int)_y;
        }

        // Общая логика ИИ для наземных врагов
        protected void UpdateGroundAI(Form form)
        {
            if (_isOnGround)
            {
                _walkTimer++;
                if (_walkTimer < WALK_DURATION)
                {
                    _x += _facingRight ? 1f : -1f;
                }
                else if (_walkTimer < WALK_DURATION * 2)
                {
                    // пауза
                }
                else
                {
                    _facingRight = !_facingRight;
                    _walkTimer = 0;
                }

                // Границы по горизонтали
                if (_x < 0) { _x = 0; _facingRight = true; }
                if (_x > form.ClientSize.Width - Sprite.Width) { _x = form.ClientSize.Width - Sprite.Width; _facingRight = false; }
            }
        }
    }
}
