using Microsoft.Win32;
using System.Windows;

namespace ForspokenPhotoPatcher
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            ((ViewModels.MainViewModel)DataContext).PropertyChanged += (_, e) =>
            {
                if (e.PropertyName == "Log")
                    LogScroll.ScrollToEnd();
            };
        }

        private void BtnBrowse_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog
            {
                Filter = "Executable files (*.exe)|*.exe|All files (*.*)|*.*",
                FileName = "FORSPOKEN.exe"
            };

            if (dlg.ShowDialog() == true)
                ((ViewModels.MainViewModel)DataContext).ExePath = dlg.FileName;
        }

        private void Window_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
                if (files.Length > 0 && files[0].EndsWith(".exe"))
                {
                    ((ViewModels.MainViewModel)DataContext).ExePath = files[0];
                }
            }
        }
    }
}
