using System.ComponentModel;

namespace POSFastFood.Models
{
    public class ChiTietHoaDon : INotifyPropertyChanged
    {
        private int _maHD;
        private int _maMon;
        private int _soLuong;
        private decimal _donGia;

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

        public int SoLuong
        {
            get => _soLuong;
            set
            {
                if (_soLuong != value)
                {
                    _soLuong = value;
                    OnPropertyChanged(nameof(SoLuong));
                    OnPropertyChanged(nameof(ThanhTien));
                }
            }
        }

        public decimal DonGia
        {
            get => _donGia;
            set
            {
                if (_donGia != value)
                {
                    _donGia = value;
                    OnPropertyChanged(nameof(DonGia));
                    OnPropertyChanged(nameof(ThanhTien));
                }
            }
        }

        // Computed property
        public decimal ThanhTien
        {
            get { return SoLuong * DonGia; }
        }

        // Navigation properties
        public HoaDon HoaDon { get; set; }
        public MonAn MonAn { get; set; }
        
        public event PropertyChangedEventHandler PropertyChanged;

        public virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

    }
}