using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using ForspokenPhotoPatcher.Services;

namespace ForspokenPhotoPatcher.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly PatcherService _patcher = new();
        private string _exePath = @"Drag .exe here or browse to path";
        private string _log = "";

        public string ExePath
        {
            get => _exePath;
            set { _exePath = value; OnPropertyChanged(); }
        }

        public string Log
        {
            get => _log;
            set { _log = value; OnPropertyChanged(); }
        }

        public ICommand PatchCommand => new RelayCommand(_ =>
        {
            AppendLog(_patcher.Patch(ExePath));
        });

        public ICommand RestoreCommand => new RelayCommand(_ =>
        {
            AppendLog(_patcher.Restore(ExePath));
        });

        private void AppendLog(string msg)
        {
            Log += $"{msg}\n";
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
