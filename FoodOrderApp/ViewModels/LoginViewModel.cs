using BCrypt.Net;
using FoodOrderApp;
using POSFastFood.Models;
using System.Windows.Input;

namespace FoodOrderApp.ViewModels
{
    public class LoginViewModel
    {
        private readonly NhanVienRepository _nhanVienRepository;
        public string TenDangNhap { get; set; }
        public string MatKhau { get; set; }
        public NhanVien LoggedInNhanVien { get; private set; }

        public ICommand LoginCommand { get; }
        public ICommand AdminLoginCommand { get; }

        public LoginViewModel()
        {
            _nhanVienRepository = new NhanVienRepository();
            LoginCommand = new RelayCommand<object>(ExecuteLogin, CanExecuteLogin);
            AdminLoginCommand = new RelayCommand<object>(ExecuteAdminLogin, _ => true);
        }

        private bool CanExecuteLogin(object parameter)
        {
            return !string.IsNullOrWhiteSpace(TenDangNhap) && !string.IsNullOrWhiteSpace(MatKhau) && MatKhau.Length >= 4;
        }

        private void ExecuteLogin(object parameter)
        {
            var nhanVien = _nhanVienRepository.LayTheoTenDangNhap(TenDangNhap);
            if (nhanVien != null && nhanVien.TrangThai && _nhanVienRepository.XacThucDangNhap(TenDangNhap, MatKhau))
            {
                LoggedInNhanVien = nhanVien;
            }
        }

        private void ExecuteAdminLogin(object parameter)
        {
            TenDangNhap = "admin";
            MatKhau = string.Empty;
        }
    }
}
