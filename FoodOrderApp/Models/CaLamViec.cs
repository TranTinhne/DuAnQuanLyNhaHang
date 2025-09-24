using System;
using System.ComponentModel;

namespace POSFastFood.Models
{
    public class CaLamViec : INotifyPropertyChanged
    {
        private int _maCa;
        private TimeSpan _gioBatDau;
        private TimeSpan _gioKetThuc;

        public int MaCa
        {
            get => _maCa;
            set
            {
                if (_maCa != value)
                {
                    _maCa = value;
                    OnPropertyChanged(nameof(MaCa));
                }
            }
        }

        public TimeSpan GioBatDau
        {
            get => _gioBatDau;
            set
            {
                if (_gioBatDau != value)
                {
                    _gioBatDau = value;
                    OnPropertyChanged(nameof(GioBatDau));
                }
            }
        }

        public TimeSpan GioKetThuc
        {
            get => _gioKetThuc;
            set
            {
                if (_gioKetThuc != value)
                {
                    _gioKetThuc = value;
                    OnPropertyChanged(nameof(GioKetThuc));
                }
            }
        }

        public string TenCa => $"{GioBatDau:hh\\:mm} - {GioKetThuc:hh\\:mm}";

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

            if (propertyName == nameof(GioBatDau) || propertyName == nameof(GioKetThuc))
            {
                OnPropertyChanged(nameof(TenCa));
            }
        }
    }
}