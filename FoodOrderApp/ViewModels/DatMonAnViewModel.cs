using POSFastFood.Models;
using POSFastFood.Repositories;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.SqlClient;
using System.Linq;

namespace FoodOrderApp.ViewModels
{
    // ViewModel quản lý logic đặt món ăn cho bàn
    public class DatMonAnViewModel : ViewModelBase
    {
        private readonly MonAnRepository _monAnRepository;
        private readonly HoaDonRepository _hoaDonRepository;
        private readonly BanAnRepository _banAnRepository;

        public ObservableCollection<LoaiMon> LoaiMons { get; private set; }
        public ObservableCollection<MonAn> MonAns { get; set; }

        private HoaDon _currentHoaDon;
        public HoaDon CurrentHoaDon
        {
            get => _currentHoaDon;
            set
            {
                _currentHoaDon = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(TotalAmount));
            }
        }

        private int _selectedMaLoai;
        public int SelectedMaLoai
        {
            get => _selectedMaLoai;
            set
            {
                _selectedMaLoai = value;
                LoadMonAnByLoai(_selectedMaLoai);
                OnPropertyChanged();
            }
        }
        private string _thongBaoTimKiem;
        public string ThongBaoTimKiem
        {
            get => _thongBaoTimKiem;
            set
            {
                _thongBaoTimKiem = value;
                OnPropertyChanged();
            }
        }

        public decimal TotalAmount => CurrentHoaDon?.ChiTietHoaDons?.Sum(c => c.ThanhTien) ?? 0;

        public DatMonAnViewModel(MonAnRepository monAnRepository, HoaDonRepository hoaDonRepository, BanAnRepository banAnRepository, int maBan)
        {
            _monAnRepository = monAnRepository;
            _hoaDonRepository = hoaDonRepository;
            _banAnRepository = banAnRepository;

            LoaiMons = new ObservableCollection<LoaiMon>(_monAnRepository.LayTatCaLoaiMon());

            // Lấy hóa đơn hiện tại của bàn, nếu chưa có thì tạo mới
            var hoaDons = _hoaDonRepository.GetHoaDonByBan(maBan);
            if (hoaDons.Any())
            {
                CurrentHoaDon = hoaDons.First();
            }
            else
            {
                try
                {
                    CurrentHoaDon = _hoaDonRepository.CreateHoaDon(maBan);
                    if (CurrentHoaDon.ChiTietHoaDons == null)
                        CurrentHoaDon.ChiTietHoaDons = new ObservableCollection<ChiTietHoaDon>();
                    _banAnRepository.CapNhatTrangThai(maBan, "Đang sử dụng");
                }
                catch (Exception ex)
                {
                    throw new Exception("Không thể tạo hóa đơn mới: " + ex.Message);
                }
            }


            LoadMonAnByLoai(0);
        }

        public void CancelHoaDon()
        {
            try
            {
                CurrentHoaDon.ChiTietHoaDons.Clear();
                _hoaDonRepository.UpdateHoaDon(CurrentHoaDon);
                OnPropertyChanged(nameof(CurrentHoaDon));
                OnPropertyChanged(nameof(TotalAmount));
                _banAnRepository.CapNhatTrangThai(CurrentHoaDon.MaBan, "Trống");
                CurrentHoaDon.TrangThai = "Đã hủy";
                _hoaDonRepository.UpdateHoaDon(CurrentHoaDon);
            }
            catch (Exception ex)
            {
                throw new Exception($"Không thể hủy hóa đơn: {ex.Message}", ex);
            }
        }

        public void LoadMonAnByLoai(int maLoai)
        {
            List<MonAn> list;
            if (maLoai == 0)
            {
                list = _monAnRepository.LayTatCaMonAn();
            }
            else
            {
                list = _monAnRepository.LayTatCaMonAn().Where(m => m.MaLoai == maLoai).ToList();
            }
            MonAns = new ObservableCollection<MonAn>(list);
            OnPropertyChanged(nameof(MonAns));
        }
        private void CalculateTotal()
        {
            if (CurrentHoaDon != null)
            {
                CurrentHoaDon.TongTien = CurrentHoaDon.ChiTietHoaDons.Sum(i => i.SoLuong * i.DonGia);
                OnPropertyChanged(nameof(CurrentHoaDon));
                OnPropertyChanged(nameof(CurrentHoaDon.TongTien));
            }
        }

        public void AddMonAnToHoaDon(MonAn monAn, int quantity)
        {
            if (CurrentHoaDon == null)
            {
                throw new InvalidOperationException("Hóa đơn hiện tại chưa được khởi tạo.");
            }

            try
            {
                var existingItem = CurrentHoaDon.ChiTietHoaDons.FirstOrDefault(i => i.MaMon == monAn.MaMon);
                if (existingItem != null)
                {
                    existingItem.SoLuong += quantity;
                }
                else
                {
                    var chiTiet = new ChiTietHoaDon
                    {
                        MaHD = CurrentHoaDon.MaHD,
                        MaMon = monAn.MaMon,
                        SoLuong = quantity,
                        DonGia = monAn.Gia,
                        MonAn = monAn
                    };
                    CurrentHoaDon.ChiTietHoaDons.Add(chiTiet);
                    _hoaDonRepository.AddChiTietHoaDon(CurrentHoaDon.MaHD, monAn.MaMon, quantity, monAn.Gia);
                }
                CalculateTotal(); // Tính lại tổng tiền
                _hoaDonRepository.UpdateHoaDon(CurrentHoaDon); // Lưu vào cơ sở dữ liệu
                OnPropertyChanged(nameof(CurrentHoaDon)); // Thông báo giao diện
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Debug.WriteLine($"SQL Error in AddMonAnToHoaDon: {ex.Message}");
                throw new Exception($"Lỗi cơ sở dữ liệu khi thêm món: {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in AddMonAnToHoaDon: {ex.Message}");
                throw new Exception($"Lỗi khi thêm món: {ex.Message}", ex);
            }
        }


        public void RemoveMonAnFromHoaDon(ChiTietHoaDon item)
        {
            try
            {
                CurrentHoaDon.ChiTietHoaDons.Remove(item);
                _hoaDonRepository.UpdateHoaDon(CurrentHoaDon);
                OnPropertyChanged(nameof(CurrentHoaDon));
                OnPropertyChanged(nameof(TotalAmount));
            }
            catch (Exception ex)
            {
                throw new Exception($"Không thể xóa món: {ex.Message}", ex);
            }
        }

        public void CheckAndHandleEmptyCart()
        {
            if (!CurrentHoaDon.ChiTietHoaDons.Any())
            {
                _banAnRepository.CapNhatTrangThai(CurrentHoaDon.MaBan, "Trống");
                CurrentHoaDon.TrangThai = "Đã thanh toán";
                _hoaDonRepository.UpdateHoaDon(CurrentHoaDon);
            }
        }

        public void UpdateMonAnQuantity(ChiTietHoaDon item, int newQuantity)
        {
            if (item != null)
            {
                try
                {
                    item.SoLuong = newQuantity;
                    CalculateTotal(); // Tính lại tổng tiền
                    _hoaDonRepository.UpdateHoaDon(CurrentHoaDon);
                    OnPropertyChanged(nameof(CurrentHoaDon));
                }
                catch (SqlException ex)
                {
                    System.Diagnostics.Debug.WriteLine($"SQL Error in UpdateMonAnQuantity: {ex.Message}");
                    throw new Exception($"Lỗi cơ sở dữ liệu khi cập nhật số lượng: {ex.Message}", ex);
                }
            }
        }

        public void SearchMonAn(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                LoadMonAnByLoai(SelectedMaLoai);
                ThongBaoTimKiem = string.Empty;
                return;
            }

            var terms = searchTerm.Trim().ToLower().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            var list = _monAnRepository.LayTatCaMonAn()
                .Where(m =>
                {
                    string ten = m.TenMon?.ToLower() ?? "";
                    string moTa = m.MoTa?.ToLower() ?? "";
                    string loai = m.LoaiMon?.TenLoai?.ToLower() ?? "";
                    return terms.All(term =>
                        ten.Contains(term) ||
                        moTa.Contains(term) ||
                        loai.Contains(term));
                });

            if (SelectedMaLoai > 0)
            {
                list = list.Where(m => m.MaLoai == SelectedMaLoai);
            }

            var resultList = list.ToList();
            MonAns = new ObservableCollection<MonAn>(resultList);
            ThongBaoTimKiem = resultList.Any() ? string.Empty : "Không tìm thấy món phù hợp";

            OnPropertyChanged(nameof(MonAns));
        }


        public void CompleteHoaDon()
        {
            CurrentHoaDon.TrangThai = "Đã thanh toán";
            _hoaDonRepository.UpdateHoaDon(CurrentHoaDon);
            _banAnRepository.CapNhatTrangThai(CurrentHoaDon.MaBan, "Trống");
        }
    }
}
