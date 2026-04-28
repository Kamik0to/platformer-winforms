namespace D_D
{
    partial class Form3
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
            this.KnightButton = new System.Windows.Forms.Button();
            this.SamuraiButton = new System.Windows.Forms.Button();
            this.MagicianButton = new System.Windows.Forms.Button();
            this.AndreButton = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // KnightButton
            // 
            this.KnightButton.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.KnightButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.KnightButton.FlatAppearance.BorderSize = 0;
            this.KnightButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Gold;
            this.KnightButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.KnightButton.Location = new System.Drawing.Point(27, 165);
            this.KnightButton.Name = "KnightButton";
            this.KnightButton.Size = new System.Drawing.Size(299, 399);
            this.KnightButton.TabIndex = 0;
            this.KnightButton.UseVisualStyleBackColor = false;
            this.KnightButton.Click += new System.EventHandler(this.KnightButton_Click);
            // 
            // SamuraiButton
            // 
            this.SamuraiButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.SamuraiButton.FlatAppearance.BorderSize = 0;
            this.SamuraiButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.SamuraiButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Gold;
            this.SamuraiButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.SamuraiButton.Location = new System.Drawing.Point(356, 165);
            this.SamuraiButton.Name = "SamuraiButton";
            this.SamuraiButton.Size = new System.Drawing.Size(299, 399);
            this.SamuraiButton.TabIndex = 1;
            this.SamuraiButton.UseVisualStyleBackColor = true;
            this.SamuraiButton.Click += new System.EventHandler(this.SamuraiButton_Click);
            // 
            // MagicianButton
            // 
            this.MagicianButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.MagicianButton.FlatAppearance.BorderSize = 0;
            this.MagicianButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Gold;
            this.MagicianButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.MagicianButton.Location = new System.Drawing.Point(687, 165);
            this.MagicianButton.Name = "MagicianButton";
            this.MagicianButton.Size = new System.Drawing.Size(299, 399);
            this.MagicianButton.TabIndex = 2;
            this.MagicianButton.UseVisualStyleBackColor = true;
            this.MagicianButton.Click += new System.EventHandler(this.MagicianButton_Click);
            // 
            // AndreButton
            // 
            this.AndreButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.AndreButton.FlatAppearance.BorderSize = 0;
            this.AndreButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Gold;
            this.AndreButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AndreButton.Location = new System.Drawing.Point(1017, 165);
            this.AndreButton.Name = "AndreButton";
            this.AndreButton.Size = new System.Drawing.Size(299, 399);
            this.AndreButton.TabIndex = 3;
            this.AndreButton.UseVisualStyleBackColor = true;
            this.AndreButton.Click += new System.EventHandler(this.AndreButton_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Old English Text MT", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(502, 42);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(369, 48);
            this.label1.TabIndex = 4;
            this.label1.Text = "Choose your character";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.ClientSize = new System.Drawing.Size(1346, 676);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.AndreButton);
            this.Controls.Add(this.MagicianButton);
            this.Controls.Add(this.SamuraiButton);
            this.Controls.Add(this.KnightButton);
            this.ForeColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "Form3";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form3";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button KnightButton;
        private System.Windows.Forms.Button SamuraiButton;
        private System.Windows.Forms.Button MagicianButton;
        private System.Windows.Forms.Button AndreButton;
        private System.Windows.Forms.Label label1;
    }
}