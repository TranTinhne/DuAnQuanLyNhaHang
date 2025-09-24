using System.ComponentModel;

namespace POSFastFood.Models
{
    public class HinhThucThanhToan : INotifyPropertyChanged
    {
        private int _maHTTT;
        private string _tenHTTT;

        public int MaHTTT
        {
            get => _maHTTT;
            set
            {
                if (_maHTTT != value)
                {
                    _maHTTT = value;
                    OnPropertyChanged(nameof(MaHTTT));
                }
            }
        }

        public string TenHTTT
        {
            get => _tenHTTT;
            set
            {
                if (_tenHTTT != value)
                {
                    _tenHTTT = value;
                    OnPropertyChanged(nameof(TenHTTT));
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}