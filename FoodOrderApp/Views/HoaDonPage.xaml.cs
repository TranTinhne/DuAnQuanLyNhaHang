using FoodOrderApp.ViewModels;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;

namespace FoodOrderApp.Views
{
    /// <summary>
    /// Modern ReportPage with enhanced UI and smooth animations
    /// Giao diện báo cáo doanh thu hiện đại với animation mượt mà
    /// </summary>
    public partial class HoaDonPage : Page
    {
        #region Private Fields
        private readonly ReportViewModel _viewModel;
        private readonly MainWindow _mainWindow;
        #endregion

        #region Constructor
        /// <summary>
        /// Khởi tạo ReportPage với ViewModel và MainWindow
        /// </summary>
        /// <param name="viewModel">ViewModel chứa logic và dữ liệu báo cáo</param>
        /// <param name="mainWindow">MainWindow để điều hướng</param>
        public HoaDonPage(ReportViewModel viewModel, MainWindow mainWindow)
        {
            _viewModel = viewModel ?? throw new ArgumentNullException(nameof(viewModel));
            _mainWindow = mainWindow ?? throw new ArgumentNullException(nameof(mainWindow));

            DataContext = _viewModel;
            InitializeComponent();

            InitializePage();
        }
        #endregion

        #region Private Methods
        /// <summary>
        /// Khởi tạo các giá trị mặc định và hiệu ứng cho trang
        /// </summary>
        private void InitializePage()
        {
            SetDefaultDateRange();
            AnimatePageLoad();
        }

        /// <summary>
        /// Thiết lập khoảng ngày mặc định: 30 ngày trước đến hôm nay
        /// </summary>
        private void SetDefaultDateRange()
        {
            var today = DateTime.Today;
            StartDatePicker.SelectedDate = today.AddDays(-30);
            EndDatePicker.SelectedDate = today;

            // Tự động load dữ liệu với khoảng ngày mặc định
            LoadReportData();
        }

        /// <summary>
        /// Tạo hiệu ứng fade-in khi trang được tải
        /// </summary>
        private void AnimatePageLoad()
        {
            this.Opacity = 0;
            var fadeIn = new DoubleAnimation
            {
                From = 0,
                To = 1,
                Duration = TimeSpan.FromMilliseconds(500),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };

            this.BeginAnimation(OpacityProperty, fadeIn);
        }

        /// <summary>
        /// Load dữ liệu báo cáo dựa trên khoảng ngày được chọn
        /// </summary>
        private void LoadReportData()
        {
            if (!StartDatePicker.SelectedDate.HasValue || !EndDatePicker.SelectedDate.HasValue)
                return;

            var startDate = StartDatePicker.SelectedDate.Value;
            var endDate = EndDatePicker.SelectedDate.Value;

            // Kiểm tra tính hợp lệ của khoảng ngày
            if (startDate > endDate)
            {
                ShowDateRangeError();
                return;
            }

            try
            {
                _viewModel.FilterByDate(startDate, endDate);
                AnimateStatsCards();
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Lỗi khi tải dữ liệu: {ex.Message}");
            }
        }

        /// <summary>
        /// Tạo hiệu ứng animation cho các thẻ thống kê
        /// </summary>
        private void AnimateStatsCards()
        {
            // Animation sẽ được thực hiện thông qua binding và triggers trong XAML
            // Có thể thêm các animation phức tạp hơn ở đây nếu cần
        }

        /// <summary>
        /// Hiển thị lỗi khi khoảng ngày không hợp lệ
        /// </summary>
        private void ShowDateRangeError()
        {
            MessageBox.Show(
                "Ngày bắt đầu không thể lớn hơn ngày kết thúc!",
                "Lỗi khoảng ngày",
                MessageBoxButton.OK,
                MessageBoxImage.Warning
            );

            // Reset về ngày hợp lệ
            if (StartDatePicker.SelectedDate > EndDatePicker.SelectedDate)
            {
                StartDatePicker.SelectedDate = EndDatePicker.SelectedDate?.AddDays(-7) ?? DateTime.Today.AddDays(-7);
            }
        }

        /// <summary>
        /// Hiển thị thông báo lỗi
        /// </summary>
        /// <param name="message">Nội dung lỗi</param>
        private void ShowErrorMessage(string message)
        {
            MessageBox.Show(
                message,
                "Lỗi hệ thống",
                MessageBoxButton.OK,
                MessageBoxImage.Error
            );
        }

        /// <summary>
        /// Tạo hiệu ứng fade-out khi rời khỏi trang
        /// </summary>
        private void AnimatePageExit(Action onCompleted)
        {
            var fadeOut = new DoubleAnimation
            {
                From = 1,
                To = 0,
                Duration = TimeSpan.FromMilliseconds(300),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn }
            };

            fadeOut.Completed += (s, e) => onCompleted?.Invoke();
            this.BeginAnimation(OpacityProperty, fadeOut);
        }
        #endregion

        #region Event Handlers
        /// <summary>
        /// Xử lý sự kiện khi người dùng nhấn nút "Quay lại"
        /// </summary>
        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            // Tạo hiệu ứng fade-out trước khi chuyển trang
            AnimatePageExit(() => _mainWindow.NavigateToTableSelection());
        }

        /// <summary>
        /// Xử lý sự kiện khi người dùng thay đổi ngày trong DatePicker
        /// </summary>
        private void DatePicker_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            // Delay nhỏ để tránh việc gọi quá nhiều lần khi user đang chọn ngày
            var timer = new System.Windows.Threading.DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(500)
            };

            timer.Tick += (s, args) =>
            {
                timer.Stop();
                LoadReportData();
            };

            timer.Start();
        }
        #endregion

        #region Public Methods
        /// <summary>
        /// Refresh dữ liệu báo cáo
        /// </summary>
        public void RefreshData()
        {
            LoadReportData();
        }

        /// <summary>
        /// Thiết lập khoảng ngày tùy chỉnh
        /// </summary>
        /// <param name="startDate">Ngày bắt đầu</param>
        /// <param name="endDate">Ngày kết thúc</param>
        public void SetDateRange(DateTime startDate, DateTime endDate)
        {
            if (startDate <= endDate)
            {
                StartDatePicker.SelectedDate = startDate;
                EndDatePicker.SelectedDate = endDate;
                LoadReportData();
            }
            else
            {
                ShowDateRangeError();
            }
        }
        #endregion
    }
}