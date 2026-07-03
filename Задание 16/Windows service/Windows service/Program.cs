using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.ServiceProcess;

namespace Windows_service
{
    public class DiskMonitorService : ServiceBase
    {
        private FileSystemWatcher watcher;
        private string logFile = @"D:\DiskMonitorLog.txt";

        public DiskMonitorService()
        {
            ServiceName = "DiskMonitorService";
        }

        protected override void OnStart(string[] args)
        {
            watcher = new FileSystemWatcher();
            watcher.Path = @"D:\";
            watcher.IncludeSubdirectories = true;
            watcher.NotifyFilter = NotifyFilters.FileName | NotifyFilters.DirectoryName;
            watcher.Filter = "*.*";

            watcher.Deleted += OnDeleted;
            watcher.EnableRaisingEvents = true;
        }

        protected override void OnStop()
        {
            watcher.EnableRaisingEvents = false;
            watcher.Deleted -= OnDeleted;
            watcher.Dispose();
        }

        private void OnDeleted(object sender, FileSystemEventArgs e)
        {
            try
            {
                File.AppendAllText(logFile,
                    $"{DateTime.Now}: удалён файл {e.FullPath}{Environment.NewLine}");
            }
            catch { }
        }

        public static void Main()
        {
            ServiceBase.Run(new DiskMonitorService());
        }
    }
}
