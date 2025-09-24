using System.ComponentModel;

namespace POSFastFood.Models
{
    public class LoaiMon : INotifyPropertyChanged
    {
        private int _maLoai;
        private string _tenLoai;

        public int MaLoai
        {
            get => _maLoai;
            set
            {
                if (_maLoai != value)
                {
                    _maLoai = value;
                    OnPropertyChanged(nameof(MaLoai));
                }
            }
        }

        public string TenLoai
        {
            get => _tenLoai;
            set
            {
                if (_tenLoai != value)
                {
                    _tenLoai = value;
                    OnPropertyChanged(nameof(TenLoai));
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