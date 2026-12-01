using System.Reflection.Emit;
using System.Timers;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        System.Windows.Forms.Timer timer;
        private void Form1_Load(object sender, EventArgs e)
        {
            timer = new System.Windows.Forms.Timer();
            timer.Interval = 5000;
            timer.Tick += Timer_Tick1;
            timer.Start();
        }

        private void Timer_Tick1(object? sender, EventArgs e)
        {
           while(true)
            {
                int a = 0;
                ++a;
            }
        }
    }
}
