using System.ComponentModel;

namespace POSFastFood.Models
{
    public class BanAn : INotifyPropertyChanged
    {
        private int _maBan;
        private string _tenBan;
        private string _trangThai;

        public int MaBan
        {
            get => _maBan;
            set
            {
                if (_maBan != value)
                {
                    _maBan = value;
                    OnPropertyChanged(nameof(MaBan));
                }
            }
        }

        public string TenBan
        {
            get => _tenBan;
            set
            {
                if (_tenBan != value)
                {
                    _tenBan = value;
                    OnPropertyChanged(nameof(TenBan));
                }
            }
        }

        public string TrangThai
        {
            get => _trangThai;
            set
            {
                if (_trangThai != value)
                {
                    _trangThai = value;
                    OnPropertyChanged(nameof(TrangThai));
                    // Notify that IsOccupied has changed as well
                    OnPropertyChanged(nameof(IsOccupied));
                    OnPropertyChanged(nameof(IsAvailable));
                }
            }
        }

        // Computed properties for UI binding
        public bool IsAvailable => TrangThai == "Trống";
        public bool IsOccupied => TrangThai == "Đang sử dụng";

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
