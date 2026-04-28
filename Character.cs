using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace D_D
{
    public abstract class Character : IDamagable
    {
        // спрайт персонажа (можно изменять только внутри этого класса и его потомков)
        public PictureBox Sprite { get; protected set; }
        // текущее количество здоровья 
        public int Health { get; set; } = 100;
        // жив ли персонаж (скращённая запись метода)
        // возвращает true если здоровье больше 0
        public bool IsAlive => Health > 0;
        // габариты для коллизий
        public Rectangle Bounds => Sprite.Bounds;
        public int MaxHealth { get; set; } = 100;
        public void Heal(int health = 100)
        {
            Health = health;
        }
        protected bool _physicallyOnGround = false; // реальная коллизия с землёй
        protected int _groundStability = 0;
        public bool _isOnGround => _groundStability > 0; // для анимации
        public int CoinCount { get; set; } = 0;      // Счётчик монет
        public int PotionCount { get; set; } = 0;    // Счётчик зелий

        // координаты и физика
        protected float _x, _y;
        
        // вертикальная скорость (для прыжков и адения)
        // положитеьное значение - падение вниз, отрицательное - подъём вверх
        protected float _velocityY = 0;
       
        // абстрактный метод обновления (каждый кадр, имеет доступ к размерам окна и списку контроллов)
        public abstract void Update(Form form);
        
        // Получение урона
        public virtual void TakeDamage(int damage)
        {
            int oldHealth = Health;
            Health = Math.Max(0, Health - damage);

            // СКРЫТЬ СПРАЙТ ПРИ СМЕРТИ:
            if (Health <= 0 && Sprite != null)
            {
                Sprite.Visible = false;
                System.Diagnostics.Debug.WriteLine($"[СМЕРТЬ] {GetType().Name} убит!");
            }
        }

        // метод гравитаци и коллзий
        protected void ApplyGravityAndCollisions(Form form)
        {
            // Физика зависит от РЕАЛЬНОГО касания земли, а не анимационного
            if (!_physicallyOnGround)
            {
                _velocityY += 0.9f;
                _y += _velocityY;
            }

            // Сброс физического состояния — будем пересчитывать
            _physicallyOnGround = false;

            // Поиск платформ
            foreach (Control c in form.Controls)
            {
                if (c is Panel || c is Label)
                {
                    var rect = new Rectangle((int)_x, (int)_y, Sprite.Width, Sprite.Height);
                    if (rect.IntersectsWith(c.Bounds) && _velocityY > 0 && rect.Top < c.Top)
                    {
                        _y = c.Top - Sprite.Height;
                        _velocityY = 0;
                        _physicallyOnGround = true;
                        break;
                    }
                }
            }

            // Пол
            if (_y > form.ClientSize.Height - Sprite.Height)
            {
                _y = form.ClientSize.Height - Sprite.Height;
                _velocityY = 0;
                _physicallyOnGround = true;
            }

            // Обновление "стабильности" для анимации
            if (_physicallyOnGround)
                _groundStability = 2;
            else
                _groundStability = Math.Max(0, _groundStability - 1);

            // Позиционирование
            Sprite.Left = (int)_x;
            Sprite.Top = (int)_y;
        }

        public static Character operator +(Character c, int heal)
        {
            if (c != null)
                c.Health = Math.Min(c.MaxHealth, c.Health + heal);
            return c;
        }


        // Метод обновления изображения
        protected void UpdateSprite(Image img)
        {
            if (img == null)
    {
        Debug.WriteLine("❌ ОШИБКА: Image == null!");
        return;
    }

    Sprite.Image = img;
    Debug.WriteLine($"→ Спрайт: {img.Width}x{img.Height}");
        }
    }
}
