using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ExtractorMaui.Services
{
    public class TimersStatusService : INotifyPropertyChanged
    {
        private int _vbsSeconds = 60;
        private int _moveSeconds = 60;
        private int _emailsSeconds = 60;
        private int _checkSeconds = 30;
        private int _deleteSeconds = 30;
        private int _smartsheetSeconds = 30;

        public int VbsSeconds
        {
            get => _vbsSeconds;
            set { _vbsSeconds = value; OnPropertyChanged(); }
        }

        public int MoveSeconds
        {
            get => _moveSeconds;
            set { _moveSeconds = value; OnPropertyChanged(); }
        }

        public int EmailsSeconds
        {
            get => _emailsSeconds;
            set { _emailsSeconds = value; OnPropertyChanged(); }
        }

        public int CheckSeconds
        {
            get => _checkSeconds;
            set { _checkSeconds = value; OnPropertyChanged(); }
        }

        public int DeleteSeconds
        {
            get => _deleteSeconds;
            set { _deleteSeconds = value; OnPropertyChanged(); }
        }

        public int SmartsheetSeconds
        {
            get => _smartsheetSeconds;
            set { _smartsheetSeconds = value; OnPropertyChanged(); }
        }
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}