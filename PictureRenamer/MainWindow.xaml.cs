namespace PictureRenamer
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Reflection;
    using System.Threading.Tasks;
    using System.Windows;

    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var files = Directory.GetFiles(this.txtFolder.Text);
            foreach (var file in files)
            {
                var fileName = Path.GetFileName(file);
                var folder = Path.GetDirectoryName(file);

                var newFilePath = Path.Combine(folder, this.txtPrefix.Text + fileName);
                File.Move(file, newFilePath);
            }
        }
    }
}