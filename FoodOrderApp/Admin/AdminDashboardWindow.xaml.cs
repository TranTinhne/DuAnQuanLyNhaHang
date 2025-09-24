using System.Windows;
using System.Windows.Controls;

namespace FoodOrderApp.Views
{
    public partial class AdminDashboardWindow : Window
    {
        public AdminDashboardWindow()
        {
            InitializeComponent();
            HienThiTrangMonAn(); // mặc định
        }

        private void MonAn_Click(object sender, RoutedEventArgs e)
        {
            HienThiTrangMonAn();
        }

        private void NhanVien_Click(object sender, RoutedEventArgs e)
        {
            NoiDungChinh.Navigate(new DanhSachNhanVienPage());
        }

        private void BanAn_Click(object sender, RoutedEventArgs e)
        {
            NoiDungChinh.Navigate(new DanhSachBanAnPage());
        }

        private void HoaDon_Click(object sender, RoutedEventArgs e)
        {
            NoiDungChinh.Navigate(new DanhSachHoaDonPage());
        }

        private void KhuyenMai_Click(object sender, RoutedEventArgs e)
        {
            NoiDungChinh.Navigate(new DanhSachKhuyenMaiPage());
        }

        private void CaLamViec_Click(object sender, RoutedEventArgs e)
        {
            NoiDungChinh.Navigate(new DanhSachCaLamPage());
        }

        private void HinhThucTT_Click(object sender, RoutedEventArgs e)
        {
            NoiDungChinh.Navigate(new DanhSachHTTTPage());
        }

        private void DangXuat_Click(object sender, RoutedEventArgs e)
        {
            var messageBox = new CustomMessageBox(this,
    "Thông báo",
    "Đã đăng xuất!",
    MessageType.Information);
            messageBox.ShowDialog();
            var loginWindow = new DangNhapWindow();
            loginWindow.Show();
            Close();
        }

        private void HienThiTrangMonAn()
        {
            var repo = new MonAnRepository();
            var vm = new MenuMonAnViewModel(repo);
            var page = new DanhSachMonPage { DataContext = vm };
            NoiDungChinh.Navigate(page);
        }
    }
}
