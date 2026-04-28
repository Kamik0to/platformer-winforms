using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace D_D
{
    public class HealingPotion : IInteractable
    {
        public PictureBox Sprite { get; private set; }
        public Rectangle Bounds => Sprite.Bounds;
        public bool IsAlive { get; private set; } = true;
        public Action<Player> OnCollect { get; set; }

        public HealingPotion(PictureBox sprite, Action<Player> onCollect = null)
        {
            Sprite = sprite;
            OnCollect = onCollect;
        }

        public void Interact(Character character)
        {
            if (character is Player player)
            {
                OnCollect?.Invoke(player);
                IsAlive = false;
                Sprite.Visible = false;
            }
        }

        public void Update(Form form) { }

        // Метод использования
        public void Use(Player player)
        {
            player += 25; // ← перегрузка оператора! красиво и коротко
            Debug.WriteLine("[ЗЕЛЬЕ] Игрок использовал зелье: +25 HP");
        }
    }
}
