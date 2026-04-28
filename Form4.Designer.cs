namespace D_D
{
    partial class Form4
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.playerBox = new System.Windows.Forms.PictureBox();
            this.enemyBox = new System.Windows.Forms.PictureBox();
            this.GameTimer = new System.Windows.Forms.Timer(this.components);
            this.healthLabel = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.potionBox = new System.Windows.Forms.PictureBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.coinBox1 = new System.Windows.Forms.PictureBox();
            this.coinsLabel = new System.Windows.Forms.Label();
            this.potionsLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.playerBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.enemyBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.potionBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.coinBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // playerBox
            // 
            this.playerBox.BackColor = System.Drawing.Color.Transparent;
            this.playerBox.Location = new System.Drawing.Point(309, 305);
            this.playerBox.Name = "playerBox";
            this.playerBox.Size = new System.Drawing.Size(97, 207);
            this.playerBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.playerBox.TabIndex = 0;
            this.playerBox.TabStop = false;
            // 
            // enemyBox
            // 
            this.enemyBox.BackColor = System.Drawing.Color.Transparent;
            this.enemyBox.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.enemyBox.Location = new System.Drawing.Point(777, 117);
            this.enemyBox.Name = "enemyBox";
            this.enemyBox.Size = new System.Drawing.Size(133, 245);
            this.enemyBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.enemyBox.TabIndex = 1;
            this.enemyBox.TabStop = false;
            // 
            // GameTimer
            // 
            this.GameTimer.Tick += new System.EventHandler(this.GameTimer_Tick);
            // 
            // healthLabel
            // 
            this.healthLabel.AutoSize = true;
            this.healthLabel.Location = new System.Drawing.Point(13, 13);
            this.healthLabel.Name = "healthLabel";
            this.healthLabel.Size = new System.Drawing.Size(44, 16);
            this.healthLabel.TabIndex = 2;
            this.healthLabel.Text = "label1";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Transparent;
            this.panel1.BackgroundImage = global::D_D.Properties.Resources.ground1;
            this.panel1.Location = new System.Drawing.Point(-6, 531);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1559, 125);
            this.panel1.TabIndex = 4;
            // 
            // potionBox
            // 
            this.potionBox.BackColor = System.Drawing.Color.Transparent;
            this.potionBox.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.potionBox.Image = global::D_D.Properties.Resources.healing_potion;
            this.potionBox.Location = new System.Drawing.Point(1162, 432);
            this.potionBox.Name = "potionBox";
            this.potionBox.Size = new System.Drawing.Size(40, 40);
            this.potionBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.potionBox.TabIndex = 5;
            this.potionBox.TabStop = false;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Gray;
            this.panel2.Location = new System.Drawing.Point(-6, 284);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(241, 23);
            this.panel2.TabIndex = 7;
            // 
            // coinBox1
            // 
            this.coinBox1.BackColor = System.Drawing.Color.Transparent;
            this.coinBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.coinBox1.Image = global::D_D.Properties.Resources.coin;
            this.coinBox1.Location = new System.Drawing.Point(147, 246);
            this.coinBox1.Name = "coinBox1";
            this.coinBox1.Size = new System.Drawing.Size(32, 32);
            this.coinBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.coinBox1.TabIndex = 8;
            this.coinBox1.TabStop = false;
            // 
            // coinsLabel
            // 
            this.coinsLabel.AutoSize = true;
            this.coinsLabel.Location = new System.Drawing.Point(13, 33);
            this.coinsLabel.Name = "coinsLabel";
            this.coinsLabel.Size = new System.Drawing.Size(69, 16);
            this.coinsLabel.TabIndex = 9;
            this.coinsLabel.Text = "coinslabel";
            // 
            // potionsLabel
            // 
            this.potionsLabel.AutoSize = true;
            this.potionsLabel.Location = new System.Drawing.Point(13, 53);
            this.potionsLabel.Name = "potionsLabel";
            this.potionsLabel.Size = new System.Drawing.Size(44, 16);
            this.potionsLabel.TabIndex = 10;
            this.potionsLabel.Text = "label1";
            // 
            // Form4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Peru;
            this.ClientSize = new System.Drawing.Size(1552, 655);
            this.Controls.Add(this.potionsLabel);
            this.Controls.Add(this.coinsLabel);
            this.Controls.Add(this.coinBox1);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.potionBox);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.healthLabel);
            this.Controls.Add(this.enemyBox);
            this.Controls.Add(this.playerBox);
            this.Name = "Form4";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form4";
            this.Load += new System.EventHandler(this.Form4_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Form4_KeyDown);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.Form4_KeyUp);
            ((System.ComponentModel.ISupportInitialize)(this.playerBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.enemyBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.potionBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.coinBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox playerBox;
        private System.Windows.Forms.PictureBox enemyBox;
        private System.Windows.Forms.Timer GameTimer;
        private System.Windows.Forms.Label healthLabel;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox potionBox;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.PictureBox coinBox1;
        private System.Windows.Forms.Label coinsLabel;
        private System.Windows.Forms.Label potionsLabel;
    }
}