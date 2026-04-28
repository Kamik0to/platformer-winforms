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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
            KnightButton.BackgroundImage = Properties.Resources.knight;
            SamuraiButton.BackgroundImage = Properties.Resources.samurai;
            AndreButton.BackgroundImage= Properties.Resources.Andre;
            MagicianButton.BackgroundImage = Properties.Resources.magician;
        }

        private void KnightButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            Image selectedImage = Properties.Resources.knight;
            var Form1 = new Form1(selectedImage);
            Form1.Icon = Properties.Resources.fairy;
            Form1.ShowDialog();
            Close();
        }

        private void SamuraiButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            Image selectedImage = Properties.Resources.samurai;
            var Form1 = new Form1(selectedImage);
            Form1.Icon = Properties.Resources.fairy;
            Form1.ShowDialog();
            Close();
        }

        private void MagicianButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            Image selectedImage = Properties.Resources.magician;
            var Form1 = new Form1(selectedImage);
            Form1.Icon = Properties.Resources.fairy;
            Form1.ShowDialog();
            Close();
        }

        private void AndreButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            Image selectedImage = Properties.Resources.Andre;
            var Form1 = new Form1(selectedImage);
            Form1.Icon = Properties.Resources.fairy;
            Form1.ShowDialog();
            Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
