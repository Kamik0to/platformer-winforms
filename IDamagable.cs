using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace D_D
{
    // Объект, способный получать урон и иметь здоровье.
    public interface IDamagable
    {
        // Габариты объекта для проверки коллизий.
        Rectangle Bounds { get; }

        // Текущее здоровье.
        int Health { get; }

        // Жив ли объект.
        bool IsAlive { get; }

        // Получить урон.
        void TakeDamage(int damage);

        void Heal(int amount);
    }
}
