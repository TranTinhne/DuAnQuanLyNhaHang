using POSFastFood.Models;
using POSFastFood.Repositories;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace FoodOrderApp.Views
{
    /// <summary>
    /// Interaction logic for PrintReceiptWindow.xaml
    /// </summary>
    public partial class InHoaDonWindow : Window
    {
        // Biến lưu thông tin đơn hàng cần in
        private readonly HoaDon _hoadon;

        // Biến lưu thông tin bàn tương ứng với đơn hàng
        private readonly BanAn _banan;

        // Constructor nhận vào một đơn hàng và ID bàn
        public InHoaDonWindow(HoaDon hoadon, int banAnId)
        {
            _hoadon = hoadon;
            var tableRepository = new BanAnRepository();
            _banan = tableRepository.LayTatCa().Find(b => b.MaBan == banAnId);
            if (_banan == null)
            {
                throw new ArgumentException($"Không tìm thấy bàn với ID {banAnId}.");
            }
            DataContext = new { CurrentOrder = _hoadon, CurrentTable = _banan };
            InitializeComponent();
        }

        // Hàm xử lý sự kiện khi người dùng nhấn nút "In"
        private void PrintButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                PrintDialog printDialog = new PrintDialog();

                // Ẩn nút trước khi in
                PrintButton.Visibility = Visibility.Collapsed;

                // Bắt buộc cập nhật lại giao diện trước khi in
                this.UpdateLayout();

                if (printDialog.ShowDialog() == true)
                {
                    printDialog.PrintVisual(this.FindName("MainGrid") as Visual, "Hóa đơn " + _hoadon.MaHD);
                }

                // Nếu muốn hiện lại nút sau khi in, bỏ comment dòng dưới
                // PrintButton.Visibility = Visibility.Visible;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi in: " + ex.Message, "Lỗi");
            }
        }


    }
}
