using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ApplicationTask13
{
    public partial class Form1 : Form
    {
        delegate int ComputeDelegate(int a, int b);

        ComputeDelegate compute;

        static int Compute(int a, int b)
        {
            Thread.Sleep(3000);
            return a + b;
        }

        public Form1()
        {
            InitializeComponent();
            compute = Compute;
        }

        private void IsComplete_Click(object sender, EventArgs e)
        {
            lblResult.Text = "Выполняется...";

            IAsyncResult result = compute.BeginInvoke(10, 20, null, null);

            Thread thread = new Thread(() =>
            {
                while (!result.IsCompleted)
                {
                    Thread.Sleep(100);
                }

                int answer = compute.EndInvoke(result);

                Invoke(new Action(() =>
                {
                    lblResult.Text = $"IsCompleted: {answer}";
                }));
            });

            thread.Start();
        }

        private void End_Click(object sender, EventArgs e)
        {
            lblResult.Text = "Выполняется...";

            IAsyncResult result = compute.BeginInvoke(30, 40, null, null);

            int answer = compute.EndInvoke(result);

            lblResult.Text = $"EndInvoke: {answer}";
        }

        private void Callback_Click(object sender, EventArgs e)
        {
            lblResult.Text = "Выполняется...";

            compute.BeginInvoke(50, 60, CallbackFunc, null);
        }

        private void CallbackFunc(IAsyncResult ar)
        {
            AsyncResult result = (AsyncResult)ar;
            ComputeDelegate del = (ComputeDelegate)result.AsyncDelegate;

            int answer = del.EndInvoke(ar);

            Invoke(new Action(() =>
            {
                lblResult.Text = $"Callback: {answer}";
            }));
        }
    }
}
