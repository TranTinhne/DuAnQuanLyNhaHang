using POSFastFood.Repositories;
using FoodOrderApp.ViewModels;
using FoodOrderApp.Views;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using System.Windows.Threading;

namespace FoodOrderApp
{
    public partial class MainWindow : Window
    {
        private readonly MonAnRepository _monAnRepository;
        private readonly BanAnRepository _banAnRepository;
        private readonly HoaDonRepository _hoaDonRepository;
        private readonly DispatcherTimer _timer;

        public MainWindow()
        {
            InitializeComponent();
            _monAnRepository = new MonAnRepository();
            _banAnRepository = new BanAnRepository();
            _hoaDonRepository = new HoaDonRepository();

            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += Timer_Tick;
            _timer.Start();
            UpdateCurrentTime();

            Loaded += MainWindow_Loaded;
        }

        // Hàm xử lý sự kiện khi nhấn nút đăng xuất, hiển thị thông báo và quay lại màn hình đăng nhập
        private void LogoutButton_Click(object sender, RoutedEventArgs e)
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
        // Điều hướng đến trang báo cáo hóa đơn (Report)
        public void NavigateToReport()
        {
            var reportVM = new ReportViewModel(_hoaDonRepository);
            MainFrame.Navigate(new HoaDonPage(reportVM, this));
        }

        // Hàm xử lý khi cửa sổ chính (MainWindow) được tải xong
        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            ShowLoading(false);
        }

        // Hàm được gọi mỗi giây bởi Timer để cập nhật thời gian hiện tại
        private void Timer_Tick(object sender, EventArgs e)
        {
            UpdateCurrentTime();
        }

        // Cập nhật thời gian hiện tại lên giao diện theo định dạng "HH:mm:ss - dd/MM/yyyy"
        private void UpdateCurrentTime()
        {
            CurrentTimeText.Text = DateTime.Now.ToString("HH:mm:ss - dd/MM/yyyy");
        }

        // Hiển thị hoặc ẩn lớp phủ loading (đang tải) trên giao diện
        public void ShowLoading(bool isShow)
        {
            LoadingOverlay.Visibility = isShow ? Visibility.Visible : Visibility.Collapsed;
        }

        // Điều hướng đến trang chọn bàn ăn (BangChonBanPage)
        public void NavigateToTableSelection()
        {
            PageTitleText.Text = "Chọn bàn";
            ShowLoading(true);

            try
            {
                var tableViewModel = new BangChonBanViewModel(_banAnRepository, _hoaDonRepository);
                var page = new BangChonBanPage(tableViewModel, this);
                MainFrame.Navigate(page);
            }
            catch (Exception ex)
            {
                HandleNavigationError("Lỗi khi mở trang chọn bàn", ex);
            }
            finally
            {
                ShowLoading(false);
            }
        }


        // Điều hướng đến trang đặt món ăn cho một bàn cụ thể
        public void NavigateToFoodOrder(int tableId)
        {
            PageTitleText.Text = "Đặt món";
            ShowLoading(true);

            try
            {
                var foodOrderViewModel = new DatMonAnViewModel(_monAnRepository, _hoaDonRepository, _banAnRepository, tableId);
                var page = new DatMonAnPage(foodOrderViewModel, this);
                MainFrame.Navigate(page);
            }
            catch (Exception ex)
            {
                HandleNavigationError("Lỗi khi mở trang đặt món", ex);
            }
            finally
            {
                ShowLoading(false);
            }
        }

        // Điều hướng đến trang thanh toán cho một bàn cụ thể
        public void NavigateToPayment(int tableId)
        {
            PageTitleText.Text = "Thanh toán";
            ShowLoading(true);

            try
            {
                var paymentViewModel = new PaymentViewModel(_hoaDonRepository, _banAnRepository, tableId);
                var page = new ThanhToanPage(paymentViewModel, this);
                MainFrame.Navigate(page);
            }
            catch (Exception ex)
            {
                HandleNavigationError("Lỗi khi mở trang thanh toán", ex);
            }
            finally
            {
                ShowLoading(false);
            }
        }

        // Xử lý lỗi khi điều hướng giữa các trang, hiển thị thông báo lỗi và quay lại trang chọn bàn
        private void HandleNavigationError(string message, Exception ex)
        {
            MessageBox.Show(
                $"{message}: {ex.Message}\n\nChi tiết lỗi: {ex.StackTrace}",
                "Lỗi điều hướng",
                MessageBoxButton.OK,
                MessageBoxImage.Error
            );

            NavigateToTableSelection();
        }


        // Sự kiện khi một điều hướng trong Frame hoàn tất (hiện chưa xử lý gì ở đây)
        private void MainFrame_Navigated(object sender, NavigationEventArgs e)
        {
        }
    }
}