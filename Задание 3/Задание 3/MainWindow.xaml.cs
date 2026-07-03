using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;

namespace Задание_3
{
    public partial class MainWindow : Window
    {
        private string currentFile;

        public MainWindow()
        {
            InitializeComponent();
        }

        private string FindFile(string directory, string fileName)
        {
            try
            {
                foreach (string file in Directory.GetFiles(directory))
                {
                    if (Path.GetFileName(file) == fileName)
                        return file;
                }

                foreach (string folder in Directory.GetDirectories(directory))
                {
                    string result = FindFile(folder, fileName);

                    if (result != null)
                        return result;
                }
            }
            catch (Exception ex)
            {
            }
            return null;
        }

        private void Find_Click(object sender, RoutedEventArgs e)
        {
            currentFile = FindFile(@"D:\", tbFileName.Text);

            if (currentFile == null)
            {
                MessageBox.Show("Файл не найден.");
                return;
            }

            tbPath.Text = currentFile;

            ShowFile(currentFile);
        }
        private void ShowFile(string path)
        {
            rtbContent.Document.Blocks.Clear();

            using (StreamReader reader = new StreamReader(path, Encoding.UTF8))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    rtbContent.Document.Blocks.Add(new Paragraph(new Run(line)));
                }
            }
        }

        private void Compress_Click(object sender, RoutedEventArgs e)
        {
            if (currentFile == null)
            {
                MessageBox.Show("Сначала найдите файл.");
                return;
            }

            using (FileStream source = new FileStream(currentFile, FileMode.Open))
            using (FileStream destination = new FileStream(currentFile + ".gzip", FileMode.Create))
            using (GZipStream gzip = new GZipStream(destination, CompressionMode.Compress))
            {
                source.CopyTo(gzip);
            }

            MessageBox.Show("Файл успешно сжат.");
        }

        private void CreateFolders(object sender, RoutedEventArgs e)
        {
            string path = @"D:\Folders";

            Directory.CreateDirectory(path);

            for (int i = 0; i < 100; i++)
            {
                Directory.CreateDirectory(
                    Path.Combine(path, $"Folder_{i}"));
            }

            MessageBox.Show("Папки созданы.");
        }

        private void DeleteFolders(object sender, RoutedEventArgs e)
        {
            string path = @"D:\Folders";

            for (int i = 0; i < 100; i++)
            {
                Directory.Delete(
                    Path.Combine(path, $"Folder_{i}"));
            }

            Directory.Delete(path);

            MessageBox.Show("Папки удалены.");
        }
    }
}
