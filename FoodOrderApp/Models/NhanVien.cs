using System.ComponentModel;

namespace POSFastFood.Models
{
    public class NhanVien : INotifyPropertyChanged
    {
        private int _maNV;
        private string _hoTen;
        private string _tenDangNhap;
        private string _matKhau; // Stores plain text during input; hashed (BCrypt) in database
        private string _vaiTro;
        private string _soDienThoai;
        private bool _trangThai;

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

        public string HoTen
        {
            get => _hoTen;
            set
            {
                if (_hoTen != value)
                {
                    _hoTen = value;
                    OnPropertyChanged(nameof(HoTen));
                }
            }
        }

        public string TenDangNhap
        {
            get => _tenDangNhap;
            set
            {
                if (_tenDangNhap != value)
                {
                    _tenDangNhap = value;
                    OnPropertyChanged(nameof(TenDangNhap));
                }
            }
        }

        public string MatKhau
        {
            get => _matKhau;
            set
            {
                if (_matKhau != value)
                {
                    _matKhau = value;
                    OnPropertyChanged(nameof(MatKhau));
                }
            }
        }

        public string VaiTro
        {
            get => _vaiTro;
            set
            {
                if (_vaiTro != value)
                {
                    _vaiTro = value;
                    OnPropertyChanged(nameof(VaiTro));
                }
            }
        }

        public string SoDienThoai
        {
            get => _soDienThoai;
            set
            {
                if (_soDienThoai != value)
                {
                    _soDienThoai = value;
                    OnPropertyChanged(nameof(SoDienThoai));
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

        public bool IsManager => VaiTro == "Quản lý";
        public bool IsEmployee => VaiTro == "Nhân viên";
        public bool IsActive => TrangThai;

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

            if (propertyName == nameof(VaiTro))
            {
                OnPropertyChanged(nameof(IsManager));
                OnPropertyChanged(nameof(IsEmployee));
            }
            else if (propertyName == nameof(TrangThai))
            {
                OnPropertyChanged(nameof(IsActive));
            }
        }
    }
}