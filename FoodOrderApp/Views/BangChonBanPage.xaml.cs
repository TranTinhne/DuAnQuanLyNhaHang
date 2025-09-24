using FoodOrderApp.ViewModels;
using System;                      // Dùng cho các kiểu dữ liệu cơ bản, Exception, v.v.
using System.Windows;              // Dùng cho các đối tượng giao diện WPF như Window, RoutedEventArgs
using System.Windows.Controls;     // Dùng cho các điều khiển giao diện như Button, Page

// Định nghĩa namespace cho các View của ứng dụng
namespace FoodOrderApp.Views
{
    /// <summary>
    /// Interaction logic for Window1.xaml
    /// </summary>

    // Lớp TableSelectionPage đại diện cho giao diện chọn bàn (mỗi bàn là 1 button)
    public partial class BangChonBanPage : Page
    {
        // ViewModel chứa dữ liệu và logic cho trang chọn bàn
        private readonly BangChonBanViewModel _viewModel;

        // Tham chiếu tới MainWindow để gọi các hàm điều hướng (navigate)
        private readonly MainWindow _mainWindow;

        // Constructor của trang TableSelectionPage, nhận vào ViewModel và MainWindow
        public BangChonBanPage(BangChonBanViewModel viewModel, MainWindow mainWindow)
        {
            // Gán ViewModel được truyền vào cho biến cục bộ
            _viewModel = viewModel;

            // Gán MainWindow được truyền vào để sau này dùng điều hướng
            _mainWindow = mainWindow;

            // Gán ViewModel làm DataContext để liên kết dữ liệu với XAML
            DataContext = _viewModel;

            // Tải giao diện từ file TableSelectionPage.xaml
            InitializeComponent();
        }

        // Hàm xử lý sự kiện khi người dùng nhấn vào một button đại diện cho bàn ăn
        private void TableButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Ép kiểu sender thành Button (chính là bàn được nhấn)
                var button = sender as Button;

                // Lấy ID bàn từ thuộc tính Tag của button (gán trong XAML)
                var tableId = (int)button.Tag;

                // Gọi hàm điều hướng sang trang đặt món của MainWindow, truyền vào tableId
                _mainWindow.NavigateToFoodOrder(tableId);
            }
            catch (Exception ex)
            {
                // Hiển thị thông báo lỗi nếu có sự cố khi chọn bàn
                MessageBox.Show("Lỗi khi chọn bàn: " + ex.Message);
            }
        }

        // Hàm xử lý khi người dùng nhấn nút "Xem báo cáo"
        private void ReportButton_Click(object sender, RoutedEventArgs e)
        {
            // Gọi hàm điều hướng sang trang báo cáo doanh thu trong MainWindow
            _mainWindow.NavigateToReport();
        }
    }
}
