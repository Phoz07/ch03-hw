namespace ch03_lab
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void runBtn_Click(object sender, EventArgs e)
        {
            for (int s = 8; s > 0; s--)
            {
                if (s <= 5)
                {
                    Blink(redLightPanel);
                }
                else
                {
                    redLightPanel.BackColor = Color.Red;
                }
                orangeLightPanel.BackColor = Color.Gray;
                greenLightPanel.BackColor = Color.Gray;
                CounterShow(s);
            }
            for (int s = 5; s > 0; s--)
            {
                redLightPanel.BackColor = Color.Gray;
                orangeLightPanel.BackColor = Color.Orange;
                greenLightPanel.BackColor = Color.Gray;
                CounterShow(s);
            }
            for (int s = 8; s > 0; s--)
            {
                redLightPanel.BackColor = Color.Gray;
                orangeLightPanel.BackColor = Color.Gray;
                if (s <= 5)
                {
                    Blink(redLightPanel);
                }
                else
                {
                    greenLightPanel.BackColor = Color.Green;
                }
                CounterShow(s);
            }
        }

        private void CounterShow(int c)
        {
            counterLb.Text = c.ToString();
            counterLb.Refresh();
            redLightPanel.Refresh();
            orangeLightPanel.Refresh();
            greenLightPanel.Refresh();
            System.Threading.Thread.Sleep(1000);
        }

        private void Blink(Panel p)
        {
            if (p.BackColor == Color.Red)
            {
                p.BackColor = Color.Red;
                redLightPanel.Refresh();
                System.Threading.Thread.Sleep(1000);
                p.BackColor = Color.Gray;
            }
            else
            {
                p.BackColor = Color.Green;
                redLightPanel.Refresh();
                System.Threading.Thread.Sleep(1000);
                p.BackColor = Color.Gray;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
