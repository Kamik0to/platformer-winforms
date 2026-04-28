using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace D_D
{
    public abstract class InteractableItem : IInteractable
    {
        protected PictureBox _sprite;
        protected float _x, _y;

        public PictureBox Sprite => _sprite;
        public Rectangle Bounds => _sprite.Bounds;
        public bool IsAlive { get; protected set; } = true;

        protected InteractableItem(PictureBox sprite, float x, float y)
        {
            _sprite = sprite;
            _x = x;
            _y = y;
            _sprite.Left = (int)_x;
            _sprite.Top = (int)_y;
            _sprite.Visible = true;
        }

        public abstract void Interact(Character character);

        public virtual void Update(Form form)
        {
            // По умолчанию — ничего, но можно добавить анимацию/покачивание
            _sprite.Left = (int)_x;
            _sprite.Top = (int)_y;
        }

        protected void Destroy()
        {
            _sprite.Visible = false;
            IsAlive = false;
        }
    }
}
