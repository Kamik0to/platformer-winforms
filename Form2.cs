using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace D_D
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            this.Hide(); // Скрываем форму входа
            var Form3 = new Form3();
            Form3.Icon = Properties.Resources.fairy;
            Form3.ShowDialog(); // Показываем главную форму модально
            this.Close(); // Закрываем приложение после закрытия MainForm
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
