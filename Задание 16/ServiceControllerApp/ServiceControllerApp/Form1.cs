using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ServiceControllerApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        void RunCommand(string cmd)
        {
            var p = new System.Diagnostics.Process();
            p.StartInfo.FileName = "cmd.exe";
            p.StartInfo.Arguments = "/c " + cmd;
            p.StartInfo.RedirectStandardOutput = true;
            p.StartInfo.UseShellExecute = false;
            p.StartInfo.CreateNoWindow = true;
            p.StartInfo.StandardOutputEncoding = Encoding.GetEncoding(866); // CP866 — кодировка cmd.exe
            p.Start();

            string output = p.StandardOutput.ReadToEnd();
            textBox1.AppendText(output + "\r\n");
        }

        private void btnInstall_Click(object sender, EventArgs e)
        {
            RunCommand("sc.exe create DiskMonitorService binPath= \"D:\\Университет\\3 курс\\Practice\\Задание 16\\Windows service\\Windows service\\bin\\Debug\\Windows service.exe\"\r\n");
        }

        private void btnUninstall_Click(object sender, EventArgs e)
        {
            RunCommand("sc delete DiskMonitorService");
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            RunCommand("sc start DiskMonitorService");
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            RunCommand("sc stop DiskMonitorService");
        }
    }
}
