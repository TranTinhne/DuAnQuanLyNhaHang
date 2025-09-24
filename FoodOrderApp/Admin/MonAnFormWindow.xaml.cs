using POSFastFood.Models;
using System.Collections.ObjectModel;
using System.Windows;

namespace FoodOrderApp.Views
{
    public partial class MonAnForm : Window
    {
        public MonAn MonAn { get; set; }
        public ObservableCollection<LoaiMon> DanhSachLoai { get; set; }

        public MonAnForm(MonAn monAn, ObservableCollection<LoaiMon> danhSachLoai)
        {
            InitializeComponent();
            MonAn = monAn;
            DanhSachLoai = danhSachLoai;
            DataContext = this;
        }

        private void Luu_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(MonAn.TenMon) || MonAn.Gia <= 0 || MonAn.MaLoai <= 0)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin (Tên món, Giá, Loại món).", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            DialogResult = true;
            Close();
        }

        private void Huy_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}