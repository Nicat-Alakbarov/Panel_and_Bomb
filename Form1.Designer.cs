namespace Panel_and_bomb
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            newgame = new Button();
            panel1 = new Panel();
            textBox1 = new TextBox();
            label1 = new Label();
            newpanel = new Button();
            bomb = new PictureBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)bomb).BeginInit();
            SuspendLayout();
            // 
            // newgame
            // 
            newgame.BackColor = Color.Navy;
            newgame.Cursor = Cursors.Hand;
            newgame.FlatStyle = FlatStyle.Popup;
            newgame.ForeColor = Color.White;
            newgame.Location = new Point(51, 38);
            newgame.Margin = new Padding(4);
            newgame.Name = "newgame";
            newgame.Size = new Size(125, 48);
            newgame.TabIndex = 0;
            newgame.Text = "Yeni oyun";
            newgame.UseVisualStyleBackColor = false;
            newgame.Click += newgame_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Teal;
            panel1.Controls.Add(textBox1);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(newpanel);
            panel1.Controls.Add(newgame);
            panel1.Location = new Point(0, 477);
            panel1.Name = "panel1";
            panel1.Size = new Size(726, 125);
            panel1.TabIndex = 1;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(519, 48);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(162, 34);
            textBox1.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.White;
            label1.Location = new Point(414, 48);
            label1.Name = "label1";
            label1.Size = new Size(100, 28);
            label1.TabIndex = 2;
            label1.Text = "Panel sayı:";
            // 
            // newpanel
            // 
            newpanel.BackColor = Color.Green;
            newpanel.Cursor = Cursors.Hand;
            newpanel.FlatStyle = FlatStyle.Popup;
            newpanel.ForeColor = Color.White;
            newpanel.Location = new Point(243, 38);
            newpanel.Margin = new Padding(4);
            newpanel.Name = "newpanel";
            newpanel.Size = new Size(125, 48);
            newpanel.TabIndex = 1;
            newpanel.Text = "Panel yarat";
            newpanel.UseVisualStyleBackColor = false;
            newpanel.Click += newpanel_Click;
            // 
            // bomb
            // 
            bomb.Image = (Image)resources.GetObject("bomb.Image");
            bomb.Location = new Point(217, 137);
            bomb.Name = "bomb";
            bomb.Size = new Size(80, 80);
            bomb.SizeMode = PictureBoxSizeMode.StretchImage;
            bomb.TabIndex = 2;
            bomb.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            ClientSize = new Size(726, 602);
            Controls.Add(bomb);
            Controls.Add(panel1);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Panel and bomb";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)bomb).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button newgame;
        private Panel panel1;
        private TextBox textBox1;
        private Label label1;
        private Button newpanel;
        private PictureBox bomb;
    }
}
