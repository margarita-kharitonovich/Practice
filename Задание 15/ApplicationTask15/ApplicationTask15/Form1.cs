using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ApplicationTask15
{
    public partial class Form1 : Form
    {
        System.Windows.Forms.Timer timer1;
        public Form1()
        {
            InitializeComponent();

            timer1 = new System.Windows.Forms.Timer();
            timer1.Interval = 2000;
            timer1.Tick += Timer1_Tick;
        }

        private void Timer1_Tick(object sender, EventArgs e)
        {
            textBox1.AppendText("Данные получены " + Environment.NewLine);
        }

        private async void btnConnect_Click(object sender, EventArgs e)
        {
            textBox1.AppendText("Подключение... " + Environment.NewLine);

            Random rnd = new Random();
            int delay = rnd.Next(3000, 5000);

            await Task.Delay(delay);

            textBox1.AppendText("Подключен к базе данных " + Environment.NewLine);

            timer1.Start();
        }

        private async void btnDisconnect_Click(object sender, EventArgs e)
        {
            timer1.Stop();

            textBox1.AppendText("Отключение... " + Environment.NewLine);

            await Task.Delay(2000);

            textBox1.AppendText("Отключено от базы данных " + Environment.NewLine);
        }
    }
}
