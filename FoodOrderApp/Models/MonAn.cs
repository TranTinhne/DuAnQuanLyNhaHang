using System.ComponentModel;

namespace POSFastFood.Models
{
    public class MonAn : INotifyPropertyChanged
    {
        private int _maMon;
        private string _tenMon;
        private decimal _gia;
        private string _moTa;
        private string _hinhAnh;
        private string _donViTinh;
        private int _soLuongTon;
        private bool _trangThai;
        private int _maLoai;

        public int MaMon
        {
            get => _maMon;
            set
            {
                if (_maMon != value)
                {
                    _maMon = value;
                    OnPropertyChanged(nameof(MaMon));
                }
            }
        }

        public string TenMon
        {
            get => _tenMon;
            set
            {
                if (_tenMon != value)
                {
                    _tenMon = value;
                    OnPropertyChanged(nameof(TenMon));
                }
            }
        }

        public decimal Gia
        {
            get => _gia;
            set
            {
                if (_gia != value)
                {
                    _gia = value;
                    OnPropertyChanged(nameof(Gia));
                }
            }
        }

        public string MoTa
        {
            get => _moTa;
            set
            {
                if (_moTa != value)
                {
                    _moTa = value;
                    OnPropertyChanged(nameof(MoTa));
                }
            }
        }

        public string HinhAnh
        {
            get => _hinhAnh;
            set
            {
                if (_hinhAnh != value)
                {
                    _hinhAnh = value;
                    OnPropertyChanged(nameof(HinhAnh));
                }
            }
        }

        public string DonViTinh
        {
            get => _donViTinh;
            set
            {
                if (_donViTinh != value)
                {
                    _donViTinh = value;
                    OnPropertyChanged(nameof(DonViTinh));
                }
            }
        }

        public int SoLuongTon
        {
            get => _soLuongTon;
            set
            {
                if (_soLuongTon != value)
                {
                    _soLuongTon = value;
                    OnPropertyChanged(nameof(SoLuongTon));
                }
            }
        }

        public bool TrangThai
        {
            get => _trangThai;
            set
            {
                if (_trangThai != value)
                {
                    _trangThai = value;
                    OnPropertyChanged(nameof(TrangThai));
                }
            }
        }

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

        // Navigation properties
        public LoaiMon LoaiMon { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}