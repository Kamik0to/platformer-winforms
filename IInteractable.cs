using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace D_D
{
    // Объект, с которым можно взаимодействовать (подобрать, активировать).
    public interface IInteractable
    {
        Rectangle Bounds { get; }
        bool IsAlive { get; }
        void Interact(Character character);
        void Update(Form form);
    }
}
