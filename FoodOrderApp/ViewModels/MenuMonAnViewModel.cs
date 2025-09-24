using FoodOrderApp.Views;
using POSFastFood.Models;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace FoodOrderApp
{
    public class MenuMonAnViewModel : INotifyPropertyChanged
    {
        private readonly MonAnRepository _monAnRepo;
        private MonAn _monAnDuocChon;

        public ObservableCollection<MonAn> DanhSachMon { get; set; }
        public ObservableCollection<LoaiMon> DanhSachLoai { get; set; }
        public ICommand ThemMonCommand { get; }
        public ICommand SuaMonCommand { get; }
        public ICommand XoaMonCommand { get; }

        public MonAn MonAnDuocChon
        {
            get => _monAnDuocChon;
            set
            {
                _monAnDuocChon = value;
                OnPropertyChanged(nameof(MonAnDuocChon));
            }
        }

        private int? _maLoaiDuocChon;
        public int? MaLoaiDuocChon
        {
            get => _maLoaiDuocChon;
            set
            {
                _maLoaiDuocChon = value;
                OnPropertyChanged(nameof(MaLoaiDuocChon));
                LocMonTheoLoai();
            }
        }

        public MenuMonAnViewModel(MonAnRepository repo)
        {
            _monAnRepo = repo;
            DanhSachMon = new ObservableCollection<MonAn>(_monAnRepo.LayTatCaMonAn());
            DanhSachLoai = new ObservableCollection<LoaiMon>(_monAnRepo.LayTatCaLoaiMon());
            ThemMonCommand = new RelayCommand<object>(ThemMon, _ => true);
            SuaMonCommand = new RelayCommand<object>(SuaMon, _ => MonAnDuocChon != null);
            XoaMonCommand = new RelayCommand<object>(XoaMon, _ => MonAnDuocChon != null);
        }

        private void ThemMon(object parameter)
        {
            var monAn = new MonAn
            {
                TrangThai = true,
                SoLuongTon = 0,
                MaLoai = DanhSachLoai.FirstOrDefault()?.MaLoai ?? 1
            };
            var form = new MonAnForm(monAn, DanhSachLoai);
            if (form.ShowDialog() == true)
            {
                _monAnRepo.ThemMonAn(monAn);
                DanhSachMon.Add(monAn);
                LocMonTheoLoai();
            }
        }

        private void SuaMon(object parameter)
        {
            if (MonAnDuocChon == null) return;
            var monAn = new MonAn
            {
                MaMon = MonAnDuocChon.MaMon,
                TenMon = MonAnDuocChon.TenMon,
                Gia = MonAnDuocChon.Gia,
                MoTa = MonAnDuocChon.MoTa,
                HinhAnh = MonAnDuocChon.HinhAnh,
                DonViTinh = MonAnDuocChon.DonViTinh,
                SoLuongTon = MonAnDuocChon.SoLuongTon,
                TrangThai = MonAnDuocChon.TrangThai,
                MaLoai = MonAnDuocChon.MaLoai
            };
            var form = new MonAnForm(monAn, DanhSachLoai);
            if (form.ShowDialog() == true)
            {
                _monAnRepo.CapNhatMonAn(monAn);
                var index = DanhSachMon.IndexOf(MonAnDuocChon);
                DanhSachMon[index] = monAn;
                MonAnDuocChon = monAn;
                LocMonTheoLoai();
            }
        }

        private void XoaMon(object parameter)
        {
            if (MonAnDuocChon == null) return;
            if (MessageBox.Show($"Bạn có chắc muốn xóa món {MonAnDuocChon.TenMon}?",
                "Xác nhận xóa", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                _monAnRepo.XoaMonAn(MonAnDuocChon.MaMon);
                DanhSachMon.Remove(MonAnDuocChon);
                MonAnDuocChon = null;
                LocMonTheoLoai();
            }
        }

        private void LocMonTheoLoai()
        {
            var monAnList = _monAnRepo.LayTatCaMonAn();
            DanhSachMon = MaLoaiDuocChon == null
                ? new ObservableCollection<MonAn>(monAnList)
                : new ObservableCollection<MonAn>(monAnList.FindAll(m => m.MaLoai == MaLoaiDuocChon.Value));
            OnPropertyChanged(nameof(DanhSachMon));
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}