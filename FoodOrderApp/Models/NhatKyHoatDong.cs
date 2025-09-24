using System;
using System.ComponentModel;

namespace POSFastFood.Models
{
    public class NhatKyHoatDong : INotifyPropertyChanged
    {
        private int _maNK;
        private int _maNV;
        private DateTime _thoiGian;
        private string _hanhDong;

        public int MaNK
        {
            get => _maNK;
            set
            {
                if (_maNK != value)
                {
                    _maNK = value;
                    OnPropertyChanged(nameof(MaNK));
                }
            }
        }

        public int MaNV
        {
            get => _maNV;
            set
            {
                if (_maNV != value)
                {
                    _maNV = value;
                    OnPropertyChanged(nameof(MaNV));
                }
            }
        }

        public DateTime ThoiGian
        {
            get => _thoiGian;
            set
            {
                if (_thoiGian != value)
                {
                    _thoiGian = value;
                    OnPropertyChanged(nameof(ThoiGian));
                }
            }
        }

        public string HanhDong
        {
            get => _hanhDong;
            set
            {
                if (_hanhDong != value)
                {
                    _hanhDong = value;
                    OnPropertyChanged(nameof(HanhDong));
                }
            }
        }
            // Navigation property
        public NhanVien NhanVien { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
    
}