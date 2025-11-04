namespace Panel_and_bomb
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        Panel prev_panel = null;
        Random r = new Random();
        Random g = new Random();
        Random b = new Random();
        int count = 0;
        Random x = new Random();
        Random y = new Random();

        private void newgame_Click(object sender, EventArgs e)
        {
            bomb.Location = new Point(x.Next(0, 646 + 1), y.Next(0, 398 + 1));
            newpanel.Enabled = true;
            count = 0;
            textBox1.Text = count.ToString();
            if (prev_panel != null) this.Controls.Remove(prev_panel);
        }

        private void newpanel_Click(object sender, EventArgs e)
        {
            textBox1.Enabled = false;
            if (prev_panel != null) this.Controls.Remove(prev_panel);
            count++;
            Panel panel = new Panel();
            this.Controls.Add(panel);
            panel.Size = new Size(bomb.Width, bomb.Height);
            panel.BackColor = Color.FromArgb(r.Next(0, 256), g.Next(0, 256), b.Next(0, 256));
            panel.Location = new Point(x.Next(0, 646 + 1), y.Next(0, 398 + 1));
            bomb.Location = new Point(x.Next(0, 646 + 1), y.Next(0, 398 + 1));
            textBox1.Text = count.ToString();
            prev_panel = panel;
            if (panel.Bounds.IntersectsWith(bomb.Bounds))
            {
                DialogResult d = MessageBox.Show($"Bomba partladı. Yaradılan panel sayı: {count}\n" +
                    $"Yeni oyuna başlamaq istəyirsiniz?", "Məlumat", MessageBoxButtons.YesNo);
                count = 0;
                newpanel.Enabled = false;
                if (d == DialogResult.Yes)
                {
                    newgame_Click(sender, e);
                }
            }
        }
    }
}
