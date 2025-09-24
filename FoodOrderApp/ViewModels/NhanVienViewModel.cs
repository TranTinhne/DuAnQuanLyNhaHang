using FoodOrderApp.Views;
using POSFastFood.Models;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace FoodOrderApp
{
    public class NhanVienViewModel : INotifyPropertyChanged
    {
        private readonly NhanVienRepository _repo;
        private NhanVien _nhanVienDuocChon;
        private string _tuKhoaTimKiem = string.Empty;
        private string _vaiTroLoc = "Tất cả";

        public ObservableCollection<NhanVien> DanhSachNhanVien { get; set; }
        public ObservableCollection<NhanVien> DanhSachNhanVienHienThi { get; set; }

        public ICommand ThemNhanVienCommand { get; }
        public ICommand SuaNhanVienCommand { get; }
        public ICommand XoaNhanVienCommand { get; }
        public ICommand VoHieuHoaCommand { get; }
        public ICommand TimKiemCommand { get; }
        public ICommand TaiLaiCommand { get; }

        public NhanVien NhanVienDuocChon
        {
            get => _nhanVienDuocChon;
            set
            {
                _nhanVienDuocChon = value;
                OnPropertyChanged(nameof(NhanVienDuocChon));
            }
        }

        public string TuKhoaTimKiem
        {
            get => _tuKhoaTimKiem;
            set
            {
                _tuKhoaTimKiem = value;
                OnPropertyChanged(nameof(TuKhoaTimKiem));
                LocDanhSach();
            }
        }

        public string VaiTroLoc
        {
            get => _vaiTroLoc;
            set
            {
                _vaiTroLoc = value;
                OnPropertyChanged(nameof(VaiTroLoc));
                LocDanhSach();
            }
        }

        public NhanVienViewModel(NhanVienRepository repo)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));

            DanhSachNhanVien = new ObservableCollection<NhanVien>();
            DanhSachNhanVienHienThi = new ObservableCollection<NhanVien>();

            ThemNhanVienCommand = new RelayCommand<object>(ThemNhanVien, _ => true);
            SuaNhanVienCommand = new RelayCommand<object>(SuaNhanVien, _ => NhanVienDuocChon != null);
            XoaNhanVienCommand = new RelayCommand<object>(XoaNhanVien, _ => NhanVienDuocChon != null);
            VoHieuHoaCommand = new RelayCommand<object>(VoHieuHoaNhanVien, _ => NhanVienDuocChon != null && NhanVienDuocChon.TrangThai);
            TimKiemCommand = new RelayCommand<object>(_ => LocDanhSach(), _ => true);
            TaiLaiCommand = new RelayCommand<object>(_ => TaiLaiDanhSach(), _ => true);

            TaiLaiDanhSach();
        }

        private void TaiLaiDanhSach()
        {
            try
            {
                var danhSach = _repo.LayTatCa();
                DanhSachNhanVien.Clear();
                foreach (var nv in danhSach)
                {
                    nv.MatKhau = null; // Clear password for security
                    DanhSachNhanVien.Add(nv);
                }
                LocDanhSach();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách nhân viên: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LocDanhSach()
        {
            DanhSachNhanVienHienThi.Clear();

            var danhSachLoc = DanhSachNhanVien.AsEnumerable();

            // Filter by search keyword
            if (!string.IsNullOrWhiteSpace(TuKhoaTimKiem))
            {
                danhSachLoc = danhSachLoc.Where(nv =>
                    (nv.HoTen != null && nv.HoTen.IndexOf(TuKhoaTimKiem, StringComparison.OrdinalIgnoreCase) >= 0) ||
                    (nv.TenDangNhap != null && nv.TenDangNhap.IndexOf(TuKhoaTimKiem, StringComparison.OrdinalIgnoreCase) >= 0) ||
                    (nv.SoDienThoai != null && nv.SoDienThoai.IndexOf(TuKhoaTimKiem, StringComparison.OrdinalIgnoreCase) >= 0));
            }

            // Filter by role
            if (VaiTroLoc != "Tất cả")
            {
                danhSachLoc = danhSachLoc.Where(nv => nv.VaiTro == VaiTroLoc);
            }

            foreach (var nv in danhSachLoc)
            {
                DanhSachNhanVienHienThi.Add(nv);
            }
        }

        private void ThemNhanVien(object parameter)
        {
            try
            {
                var nhanVien = new NhanVien
                {
                    TrangThai = true,
                    VaiTro = "Nhân viên"
                };

                var form = new NhanVienForm(nhanVien);
                if (form.ShowDialog() == true)
                {
                    int maNV = _repo.ThemNhanVien(nhanVien);
                    nhanVien.MaNV = maNV;
                    nhanVien.MatKhau = null; // Clear password for security
                    DanhSachNhanVien.Add(nhanVien);
                    LocDanhSach();
                    MessageBox.Show("Thêm nhân viên thành công!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi thêm nhân viên: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SuaNhanVien(object parameter)
        {
            if (NhanVienDuocChon == null) return;

            try
            {
                var nhanVien = new NhanVien
                {
                    MaNV = NhanVienDuocChon.MaNV,
                    HoTen = NhanVienDuocChon.HoTen,
                    TenDangNhap = NhanVienDuocChon.TenDangNhap,
                    MatKhau = null, // Clear for editing
                    VaiTro = NhanVienDuocChon.VaiTro,
                    SoDienThoai = NhanVienDuocChon.SoDienThoai,
                    TrangThai = NhanVienDuocChon.TrangThai
                };

                var form = new NhanVienForm(nhanVien, isEdit: true);
                if (form.ShowDialog() == true)
                {
                    if (string.IsNullOrEmpty(nhanVien.MatKhau))
                    {
                        nhanVien.MatKhau = NhanVienDuocChon.MatKhau; // Retain existing password if unchanged
                    }
                    _repo.CapNhatNhanVien(nhanVien);
                    var index = DanhSachNhanVien.IndexOf(NhanVienDuocChon);
                    if (index >= 0)
                    {
                        nhanVien.MatKhau = null; // Clear password for display
                        DanhSachNhanVien[index] = nhanVien;
                        NhanVienDuocChon = nhanVien;
                    }
                    LocDanhSach();
                    MessageBox.Show("Cập nhật nhân viên thành công!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi cập nhật nhân viên: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void XoaNhanVien(object parameter)
        {
            if (NhanVienDuocChon == null) return;

            try
            {
                var result = MessageBox.Show(
                    $"Bạn có chắc muốn xóa nhân viên '{NhanVienDuocChon.HoTen}'?\n\nLưu ý: Nhân viên đã có đơn hàng không thể xóa được.",
                    "Xác nhận xóa", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    _repo.XoaNhanVien(NhanVienDuocChon.MaNV);
                    DanhSachNhanVien.Remove(NhanVienDuocChon);
                    LocDanhSach();
                    NhanVienDuocChon = null;
                    MessageBox.Show("Xóa nhân viên thành công!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xóa nhân viên: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                if (ex.Message.Contains("đã có đơn hàng"))
                {
                    var disableResult = MessageBox.Show(
                        "Bạn có muốn vô hiệu hóa nhân viên này thay vì xóa không?",
                        "Vô hiệu hóa nhân viên?", MessageBoxButton.YesNo, MessageBoxImage.Question);
                    if (disableResult == MessageBoxResult.Yes)
                    {
                        VoHieuHoaNhanVien(parameter);
                    }
                }
            }
        }

        private void VoHieuHoaNhanVien(object parameter)
        {
            if (NhanVienDuocChon == null || !NhanVienDuocChon.TrangThai) return;

            try
            {
                var result = MessageBox.Show(
                    $"Bạn có chắc muốn vô hiệu hóa nhân viên '{NhanVienDuocChon.HoTen}'?",
                    "Xác nhận vô hiệu hóa", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    _repo.VoHieuHoaNhanVien(NhanVienDuocChon.MaNV);
                    NhanVienDuocChon.TrangThai = false;
                    OnPropertyChanged(nameof(DanhSachNhanVien));
                    LocDanhSach();
                    MessageBox.Show("Vô hiệu hóa nhân viên thành công!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi vô hiệu hóa nhân viên: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}