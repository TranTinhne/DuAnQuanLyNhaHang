using FoodOrderApp.ViewModels;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace FoodOrderApp.Views
{
    /// <summary>
    /// Interaction logic for PaymentPage.xaml
    /// </summary>
    public partial class ThanhToanPage : Page
    {
        private readonly PaymentViewModel _viewModel;
        private readonly MainWindow _mainWindow;

        public ThanhToanPage(PaymentViewModel viewModel, MainWindow mainWindow)
        {
            _viewModel = viewModel;
            _mainWindow = mainWindow;
            DataContext = _viewModel;
            InitializeComponent();
        }

        // Hàm xử lý khi người dùng nhấn nút "Hủy"
        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            _mainWindow.NavigateToFoodOrder(_viewModel.CurrentHoaDon.MaBan);
        }

        // Hàm xử lý khi người dùng nhấn nút "Xác nhận thanh toán"
        private void ConfirmButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _viewModel.ProcessPayment();
                var messageBox = new CustomMessageBox(
                    _mainWindow,
                    "Thông báo",
                    $"Thanh toán thành công bằng {(_viewModel.PaymentMethods.FirstOrDefault(p => p.MaHTTT == _viewModel.SelectedPaymentMethodId)?.TenHTTT ?? "phương thức không xác định")}!",
                    MessageType.Success
                );
                messageBox.ShowDialog();
                _mainWindow.NavigateToTableSelection();
            }
            catch (Exception ex)
            {
                var messageBox = new CustomMessageBox(
                    _mainWindow,
                    "Lỗi",
                    $"Lỗi khi thanh toán: {ex.Message}",
                    MessageType.Error
                );
                messageBox.ShowDialog();
            }
        }
    }
}