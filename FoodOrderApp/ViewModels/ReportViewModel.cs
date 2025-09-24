using POSFastFood.Models;
using POSFastFood.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;

namespace FoodOrderApp.ViewModels
{
    // ViewModel quản lý logic cho màn hình báo cáo doanh thu
    public class ReportViewModel : ViewModelBase
    {
        // Repository để truy xuất dữ liệu hóa đơn
        private readonly HoaDonRepository _hoaDonRepository;

        // Danh sách các hóa đơn đã thanh toán (hiển thị trong báo cáo)
        public List<HoaDon> PaidOrders { get; private set; }

        // Tổng doanh thu từ các hóa đơn đã thanh toán
        public decimal TotalRevenue => PaidOrders.Sum(hd => hd.TongTien);

        // Tổng số hóa đơn đã thanh toán
        public int TotalOrderCount => PaidOrders.Count;

        // Constructor nhận repository hóa đơn, đồng thời tải dữ liệu ban đầu
        public ReportViewModel(HoaDonRepository hoaDonRepository)
        {
            _hoaDonRepository = hoaDonRepository;
            LoadData();
        }

        // Tải tất cả hóa đơn đã thanh toán
        private void LoadData()
        {
            PaidOrders = _hoaDonRepository.GetAllHoaDon()
                .Where(hd => hd.TrangThai == "Đã thanh toán")
                .ToList();

            OnPropertyChanged(nameof(PaidOrders));
            OnPropertyChanged(nameof(TotalRevenue));
            OnPropertyChanged(nameof(TotalOrderCount));
        }

        // Lọc báo cáo theo khoảng thời gian
        public void FilterByDate(DateTime startDate, DateTime endDate)
        {
            PaidOrders = _hoaDonRepository.GetAllHoaDon()
                .Where(hd => hd.TrangThai == "Đã thanh toán"
                             && hd.NgayLap.Date >= startDate.Date
                             && hd.NgayLap.Date <= endDate.Date)
                .ToList();

            OnPropertyChanged(nameof(PaidOrders));
            OnPropertyChanged(nameof(TotalRevenue));
            OnPropertyChanged(nameof(TotalOrderCount));
        }
    }
}
