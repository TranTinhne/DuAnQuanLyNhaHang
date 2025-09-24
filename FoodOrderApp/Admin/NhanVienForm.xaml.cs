using POSFastFood.Models;
using System.Windows;

namespace FoodOrderApp.Views
{
    public partial class NhanVienForm : Window
    {
        private readonly bool _isEdit;

        public NhanVienForm(NhanVien nhanVien, bool isEdit = false)
        {
            InitializeComponent();
            DataContext = nhanVien;
            _isEdit = isEdit;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            var nhanVien = (NhanVien)DataContext;
            nhanVien.MatKhau = PasswordBox.Password;

            if (string.IsNullOrEmpty(nhanVien.HoTen) || string.IsNullOrEmpty(nhanVien.TenDangNhap))
            {
                MessageBox.Show("Họ tên và tên đăng nhập là bắt buộc!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!_isEdit && string.IsNullOrEmpty(nhanVien.MatKhau))
            {
                MessageBox.Show("Mật khẩu là bắt buộc cho nhân viên mới!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}