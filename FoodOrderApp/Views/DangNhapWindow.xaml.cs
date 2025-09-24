using FoodOrderApp.ViewModels;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace FoodOrderApp.Views
{
    public partial class DangNhapWindow : Window
    {
        private readonly LoginViewModel _viewModel;

        public DangNhapWindow()
        {
            InitializeComponent();
            _viewModel = new LoginViewModel();
            DataContext = _viewModel;

            Loaded += (s, e) => StaffIdBox.Focus();

            UpdateLoginButtonState();
        }

        // Kiểm tra và cập nhật trạng thái của nút đăng nhập dựa trên dữ liệu nhập vào
        private void UpdateLoginButtonState()
        {
            LoginButton.IsEnabled = true;
        }

        // Xử lý sự kiện khi nút đăng nhập được nhấn, gọi hàm AttemptLogin
        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            AttemptLogin();
        }

        // Thực hiện quá trình đăng nhập, kiểm tra thông tin và điều hướng giao diện
        private void AttemptLogin()
        {
            if (string.IsNullOrWhiteSpace(StaffIdBox.Text))
            {
                var messageBox = new CustomMessageBox(this,
                    "Thông báo",
                    "Vui lòng nhập mã nhân viên!",
                    MessageType.Warning);
                messageBox.ShowDialog();
                StaffIdBox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(PinBox.Password) || PinBox.Password.Length < 4)
            {
                var messageBox = new CustomMessageBox(this,
                     "Thông báo",
                     "Vui lòng nhập mã PIN hợp lệ (ít nhất 4 số)!",
                     MessageType.Warning);
                messageBox.ShowDialog();
                PinBox.Focus();
                return;
            }

            _viewModel.TenDangNhap = StaffIdBox.Text;
            _viewModel.MatKhau = PinBox.Password;
            Console.WriteLine($"TenDangNhap: {_viewModel.TenDangNhap}, MatKhau: {_viewModel.MatKhau}");

            try
            {
                _viewModel.LoginCommand.Execute(null);
                if (_viewModel.LoggedInNhanVien != null)
                {
                    var messageBox = new CustomMessageBox(this,
                        "Đăng nhập thành công",
                        $"Xin chào {_viewModel.LoggedInNhanVien.HoTen} ({_viewModel.LoggedInNhanVien.VaiTro})",
                        MessageType.Information);
                    messageBox.ShowDialog();

                    if (_viewModel.LoggedInNhanVien.VaiTro == "Quản lý")
                    {
                        var adminWindow = new AdminDashboardWindow();
                        adminWindow.Show();
                        Close();
                    }
                    else
                    {
                        var mainWindow = new MainWindow();
                        mainWindow.NavigateToTableSelection();
                        mainWindow.Show();
                        Close();
                    }
                }
                else
                {
                    var messageBox = new CustomMessageBox(this,
                       "Lỗi đăng nhập",
                       "Sai mã nhân viên hoặc mã PIN!",
                       MessageType.Error);
                    messageBox.ShowDialog();
                    PinBox.Password = string.Empty;
                    PinBox.Focus();
                }
            }
           
            catch (Exception ex)
            {
                var messageBox = new CustomMessageBox(this,
                    "Lỗi hệ thống",
                    $"Lỗi: {ex.Message}",
                    MessageType.Error);
                messageBox.ShowDialog();
            }
        }
      
        // Xử lý sự kiện khi nhấn các nút số trên bàn phím ảo để nhập mã PIN
        private void NumPad_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag != null)
            {
                if (PinBox.Password.Length < PinBox.MaxLength)
                {
                    PinBox.Password += button.Tag.ToString();
                }

                if (PinBox.Password.Length == 6 && !string.IsNullOrWhiteSpace(StaffIdBox.Text))
                {
                    AttemptLogin();
                }
            }
        }

        // Xóa ký tự cuối cùng trong ô mã PIN khi nhấn nút Backspace
        private void Backspace_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(PinBox.Password))
            {
                PinBox.Password = PinBox.Password.Substring(0, PinBox.Password.Length - 1);
            }
        }

        // Xóa toàn bộ nội dung ô mã PIN khi nhấn nút Clear
        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            PinBox.Password = string.Empty;
        }

        // Xử lý sự kiện nhấn phím trong ô mã PIN, hỗ trợ đăng nhập bằng phím Enter
        private void PinBox_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                e.Handled = true;
                AttemptLogin();
            }
            else
            {
                e.Handled = true;
            }
        }

        // Điền sẵn mã nhân viên "admin" và focus vào ô mã PIN khi nhấn nút đăng nhập admin
        private void AdminLogin_Click(object sender, RoutedEventArgs e)
        {
            StaffIdBox.Text = "admin";
            PinBox.Password = string.Empty;
            PinBox.Focus();
        }
    }
}