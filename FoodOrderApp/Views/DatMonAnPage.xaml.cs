using POSFastFood.Models;
using FoodOrderApp.ViewModels;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace FoodOrderApp.Views
{
    public partial class DatMonAnPage : Page
    {
        private readonly DatMonAnViewModel _viewModel;
        private readonly MainWindow _mainWindow;
        private readonly MonAnRepository _monAnRepository;

        public DatMonAnPage(DatMonAnViewModel viewModel, MainWindow mainWindow)
        {
            InitializeComponent();
            _viewModel = viewModel;
            _mainWindow = mainWindow;
            _monAnRepository = new MonAnRepository();
            DataContext = _viewModel;
            System.Diagnostics.Debug.WriteLine($"DatMonAnPage initialized: TongTien = {_viewModel.CurrentHoaDon?.TongTien}");

            LoadInitialData();
        }

        // Tải dữ liệu món ăn khi vào trang
        private void LoadInitialData()
        {
            if (_viewModel.MonAns == null || !_viewModel.MonAns.Any())
            {
                _viewModel.SelectedMaLoai = 0;
                _viewModel.LoadMonAnByLoai(0);
            }
            System.Diagnostics.Debug.WriteLine($"Initial Items count: {_viewModel.CurrentHoaDon.ChiTietHoaDons.Count}");
        }

        // Sự kiện khi nhấn nút "Quay lại"
        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (!_viewModel.CurrentHoaDon.ChiTietHoaDons.Any())
            {
                _viewModel.CancelHoaDon();
            }
            _mainWindow.NavigateToTableSelection();
        }

        // Sự kiện khi nhấn nút "Thêm món ăn"
        private void AddFoodButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button?.Tag == null || !int.TryParse(button.Tag.ToString(), out int foodId))
            {
                var messageBox = new CustomMessageBox(_mainWindow, "Lỗi", "Mã món ăn không hợp lệ.", MessageType.Error);
                messageBox.ShowDialog();
                return;
            }

            var food = _viewModel.MonAns.FirstOrDefault(f => f.MaMon == foodId);
            if (food != null)
            {
                if (_viewModel.CurrentHoaDon == null)
                {
                    var messageBox = new CustomMessageBox(_mainWindow, "Lỗi", "Hóa đơn chưa được khởi tạo.", MessageType.Error);
                    messageBox.ShowDialog();
                    return;
                }
                try
                {
                    _viewModel.AddMonAnToHoaDon(food, 1);
                    System.Diagnostics.Debug.WriteLine($"Added food: {food.TenMon}, TongTien: {_viewModel.CurrentHoaDon.TongTien}");
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error in AddFoodButton_Click: {ex.Message}");
                    var messageBox = new CustomMessageBox(_mainWindow, "Lỗi", $"Lỗi khi thêm món: {ex.Message}", MessageType.Error);
                    messageBox.ShowDialog();
                }
            }
            else
            {
                var messageBox = new CustomMessageBox(_mainWindow, "Lỗi", "Không tìm thấy món ăn.", MessageType.Error);
                messageBox.ShowDialog();
            }
        }

        // Sự kiện khi nhấn nút "Xóa món khỏi giỏ hàng"
        private void RemoveFoodButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var foodId = (int)button.Tag;
            var item = _viewModel.CurrentHoaDon.ChiTietHoaDons.FirstOrDefault(i => i.MaMon == foodId);
            if (item != null)
            {
                try
                {
                    _viewModel.RemoveMonAnFromHoaDon(item);
                    System.Diagnostics.Debug.WriteLine($"Removed food ID: {foodId}, Items count: {_viewModel.CurrentHoaDon.ChiTietHoaDons.Count}");

                    _viewModel.CheckAndHandleEmptyCart();

                    if (!_viewModel.CurrentHoaDon.ChiTietHoaDons.Any())
                    {
                        _mainWindow.NavigateToTableSelection();
                    }
                }
                catch (Exception ex)
                {
                    var messageBox = new CustomMessageBox(_mainWindow, "Lỗi", $"Lỗi khi xóa món: {ex.Message}", MessageType.Error);
                    messageBox.ShowDialog();
                }
            }
        }

        // Sự kiện khi nhấn nút tăng số lượng món ăn
        private void IncreaseQuantityButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button?.Tag == null || !int.TryParse(button.Tag.ToString(), out int foodId))
            {
                var messageBox = new CustomMessageBox(_mainWindow, "Lỗi", "Mã món ăn không hợp lệ.", MessageType.Error);
                messageBox.ShowDialog();
                return;
            }

            var item = _viewModel.CurrentHoaDon?.ChiTietHoaDons.FirstOrDefault(i => i.MaMon == foodId);
            if (item != null)
            {
                try
                {
                    _viewModel.UpdateMonAnQuantity(item, item.SoLuong + 1);
                    System.Diagnostics.Debug.WriteLine($"Increased quantity for food ID: {foodId}, New quantity: {item.SoLuong}");
                }
                catch (Exception ex)
                {
                    var messageBox = new CustomMessageBox(_mainWindow, "Lỗi", $"Lỗi khi tăng số lượng: {ex.Message}", MessageType.Error);
                    messageBox.ShowDialog();
                }
            }
            else
            {
                var messageBox = new CustomMessageBox(_mainWindow, "Lỗi", "Món ăn không tồn tại trong hóa đơn.", MessageType.Error);
                messageBox.ShowDialog();
            }
        }

        // Sự kiện khi nhấn nút giảm số lượng món ăn
        private void DecreaseQuantityButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var foodId = (int)button.Tag;
            var item = _viewModel.CurrentHoaDon.ChiTietHoaDons.FirstOrDefault(i => i.MaMon == foodId);
            if (item != null)
            {
                try
                {
                    if (item.SoLuong > 1)
                    {
                        _viewModel.UpdateMonAnQuantity(item, item.SoLuong - 1);
                        System.Diagnostics.Debug.WriteLine($"Decreased quantity for food ID: {foodId}, New quantity: {item.SoLuong}");
                    }
                    else
                    {
                        _viewModel.RemoveMonAnFromHoaDon(item);
                        System.Diagnostics.Debug.WriteLine($"Removed food ID: {foodId} due to quantity = 1");

                        _viewModel.CheckAndHandleEmptyCart();

                        if (!_viewModel.CurrentHoaDon.ChiTietHoaDons.Any())
                        {
                            _mainWindow.NavigateToTableSelection();
                        }
                    }
                }
                catch (Exception ex)
                {
                    var messageBox = new CustomMessageBox(_mainWindow, "Lỗi", $"Lỗi khi giảm số lượng: {ex.Message}", MessageType.Error);
                    messageBox.ShowDialog();
                }
            }
        }

        // Sự kiện khi người dùng nhập tìm kiếm món ăn
        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            var textBox = sender as TextBox;
            _viewModel.SearchMonAn(textBox.Text);
        }

        // Sự kiện khi nhấn nút "Thanh toán"
        private void PaymentButton_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel.CurrentHoaDon.ChiTietHoaDons.Count > 0)
            {
                _mainWindow.NavigateToPayment(_viewModel.CurrentHoaDon.MaHD);
            }
            else
            {
                var messageBox = new CustomMessageBox(_mainWindow, "Thông báo", "Vui lòng chọn ít nhất một món ăn trước khi thanh toán.", MessageType.Information);
                messageBox.ShowDialog();
            }
        }

        // Sự kiện khi nhấn nút "Hủy đơn hàng"
        private void CancelOrderButton_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel.CurrentHoaDon.ChiTietHoaDons.Count == 0)
            {
                var messageBox = new CustomMessageBox(_mainWindow, "Thông báo", "Không có món nào để hủy.", MessageType.Information);
                messageBox.ShowDialog();
                _mainWindow.NavigateToTableSelection();
                return;
            }

            var messageBoxConfirm = new CustomMessageBox(_mainWindow, "Xác nhận", "Bạn có chắc chắn muốn hủy đặt bàn và xóa toàn bộ món đã chọn?", MessageType.Warning);
            messageBoxConfirm.ShowDialog();

            // Check if the dialog was closed with OK (CustomMessageBox closes on OK button click)
            if (messageBoxConfirm.DialogResult == true)
            {
                try
                {
                    _viewModel.CancelHoaDon();
                    var messageBoxSuccess = new CustomMessageBox(_mainWindow, "Thông báo", "Đã hủy đặt bàn.", MessageType.Information);
                    messageBoxSuccess.ShowDialog();
                    _mainWindow.NavigateToTableSelection();
                }
                catch (Exception ex)
                {
                    var messageBoxError = new CustomMessageBox(_mainWindow, "Lỗi", $"Lỗi khi hủy đặt bàn: {ex.Message}", MessageType.Error);
                    messageBoxError.ShowDialog();
                }
            }
        }

        // Sự kiện khi nhấn nút "In hóa đơn"
        private void PrintButton_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel.CurrentHoaDon.ChiTietHoaDons.Count > 0)
            {
                var printWindow = new InHoaDonWindow(_viewModel.CurrentHoaDon, _viewModel.CurrentHoaDon.MaBan);
                printWindow.ShowDialog();
            }
            else
            {
                var messageBox = new CustomMessageBox(_mainWindow, "Thông báo", "Vui lòng chọn ít nhất một món ăn trước khi in hóa đơn.", MessageType.Information);
                messageBox.ShowDialog();
            }
        }
    }
}