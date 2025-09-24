using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;

namespace POSFastFood.Models
{
    public class HoaDon : INotifyPropertyChanged
    {
        private int _maHD;
        private int _maBan;
        private int _maNV;
        private DateTime _ngayLap;
        private decimal _tongTien;
        public decimal TongTien
        {
            get => _tongTien;
            set
            {
                if (_tongTien != value)
                {
                    _tongTien = value;
                    OnPropertyChanged(nameof(TongTien));
                }
            }
        }
        private decimal _thueVAT;
        private int? _maKM;
        private int _maCa;
        private int _maHTTT;
        private string _trangThai;
        private string _kieuDon;

        private byte[] _rowVersion;
        public byte[] RowVersion
        {
            get => _rowVersion;
            set
            {
                _rowVersion = value;
                OnPropertyChanged(nameof(RowVersion));
            }
        }

        public int MaHD
        {
            get => _maHD;
            set
            {
                if (_maHD != value)
                {
                    _maHD = value;
                    OnPropertyChanged(nameof(MaHD));
                }
            }
        }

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

        public DateTime NgayLap
        {
            get => _ngayLap;
            set
            {
                if (_ngayLap != value)
                {
                    _ngayLap = value;
                    OnPropertyChanged(nameof(NgayLap));
                }
            }
        }
        public decimal ThueVAT
        {
            get => _thueVAT;
            set
            {
                if (_thueVAT != value)
                {
                    _thueVAT = value;
                    OnPropertyChanged(nameof(ThueVAT));
                }
            }
        }

        public int? MaKM
        {
            get => _maKM;
            set
            {
                if (_maKM != value)
                {
                    _maKM = value;
                    OnPropertyChanged(nameof(MaKM));
                }
            }
        }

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

        public string TrangThai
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

        public string KieuDon
        {
            get => _kieuDon;
            set
            {
                if (_kieuDon != value)
                {
                    _kieuDon = value;
                    OnPropertyChanged(nameof(KieuDon));
                }
            }
        }
        public HoaDon()
        {
            ChiTietHoaDons = new ObservableCollection<ChiTietHoaDon>();
        }
        // Navigation properties
        public BanAn BanAn { get; set; }
        public NhanVien NhanVien { get; set; }
        public KhuyenMai KhuyenMai { get; set; }
        public CaLamViec CaLamViec { get; set; }
        public HinhThucThanhToan HinhThucThanhToan { get; set; }
        public ObservableCollection<ChiTietHoaDon> ChiTietHoaDons { get; set; }


        public int ItemCount => ChiTietHoaDons?.Sum(c => c.SoLuong) ?? 0;

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            if (propertyName == nameof(ChiTietHoaDons))
            {
                OnPropertyChanged(nameof(ItemCount));
            }
        }
    }
}