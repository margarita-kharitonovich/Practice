using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Reflection;
using System.Security;
using System.Security.Permissions;
using System.Security.Policy;

namespace SafeAssemblyRunner
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            comboBoxMode.Items.Add("Только выполнение кода");
            comboBoxMode.Items.Add("Выполнение + чтение файлов");
            comboBoxMode.Items.Add("Выполнение + чтение/запись в файлы");
            comboBoxMode.SelectedIndex = 0;
        }

        private void buttonBrowse_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = "Исполняемые файлы (*.exe)|*.exe";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    textBoxAssemblyPath.Text = ofd.FileName;
                }
            }
        }

        private void buttonRun_Click(object sender, EventArgs e)
        {
            string path = textBoxAssemblyPath.Text;

            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                MessageBox.Show("Укажите корректный путь к сборке.");
                return;
            }

            try
            {
                var permissions = CreatePermissionSetForMode(comboBoxMode.SelectedIndex);
                textBoxLog.AppendText($"Запуск сборки: {path}\r\n");
                textBoxLog.AppendText($"Режим: {comboBoxMode.SelectedItem}\r\n");

                var runner = new SandboxRunner(textBoxLog);
                runner.RunAssemblyWithLimitedPermissions(path, permissions);

                textBoxLog.AppendText("Запуск завершён.\r\n\r\n");
            }
            catch (Exception ex)
            {
                textBoxLog.AppendText("Ошибка: " + ex.Message + "\r\n\r\n");
            }
        }

        private PermissionSet CreatePermissionSetForMode(int mode)
        {
            var ps = new PermissionSet(PermissionState.Unrestricted);
            return ps;
        }

        //private PermissionSet CreatePermissionSetForMode(int mode)
        //{
        //    var ps = new PermissionSet(PermissionState.None);

        //    ps.AddPermission(new SecurityPermission(SecurityPermissionFlag.Execution));

        //    string path = textBoxAssemblyPath.Text;
        //    string folder = Path.GetDirectoryName(path);

        //    ps.AddPermission(new FileIOPermission(FileIOPermissionAccess.Read, path));

        //    switch (mode)
        //    {
        //        case 0:
        //            break;

        //        case 1:
        //            ps.AddPermission(new FileIOPermission(FileIOPermissionAccess.Read, folder));
        //            break;

        //        case 2:
        //            ps.AddPermission(new FileIOPermission(FileIOPermissionAccess.Read | FileIOPermissionAccess.Write, folder));
        //            break;
        //    }

        //    return ps;
        //}

        public class SandboxRunner
        {
            private readonly TextBox _log;

            public SandboxRunner(TextBox log)
            {
                _log = log;
            }

            public void RunAssemblyWithLimitedPermissions(string assemblyPath, PermissionSet permissions)
            {
                var evidence = new Evidence();
                evidence.AddHostEvidence(new Zone(SecurityZone.MyComputer));

                var setup = new AppDomainSetup
                {
                    ApplicationBase = Path.GetDirectoryName(assemblyPath)
                };

                _log.AppendText("Создание AppDomain...\r\n");

                var sandbox = AppDomain.CreateDomain("SandboxDomain", evidence, setup, permissions);

                try
                {
                    _log.AppendText("Выполнение сборки...\r\n");
                    sandbox.ExecuteAssembly(assemblyPath);
                }
                catch (Exception ex)
                {
                    _log.AppendText("Исключение: " + ex.Message + "\r\n");
                }
                finally
                {
                    _log.AppendText("Выгрузка...\r\n");
                    AppDomain.Unload(sandbox);
                }
            }
        }
    }
}
