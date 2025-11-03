using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace laba11
{
    public partial class Form1 : Form
    {
        private readonly StopWatchDemo stopWatch;
        private int hours = 0;
        private int minutrrs = 0;
        private int seconds = 0;
        private int milliseconds = 0;

        public Form1()
        {
            InitializeComponent();
            stopWatch = new StopWatchDemo(15);
            timer1.Interval = 10;
        }
        public void Updatel()
        {
            label1.Text = stopWatch.GetFormatedTime();
        }

        private void startBTN_Click(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void resetBTN_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            stopWatch.Reset();

        }

        private void stopBTN_Click(object sender, EventArgs e)
        {
            timer1.Stop();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            stopWatch.Tick();
            Updatel();
        }
    }
}
