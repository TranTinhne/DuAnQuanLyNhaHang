using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace FoodOrderApp.Views
{
    // Enum đại diện cho các loại thông báo
    public enum MessageType
    {
        Information,
        Error,
        Warning,
        Success
    }

    public partial class CustomMessageBox : Window
    {
        // Các thuộc tính dùng cho data binding với XAML
        public new string Title { get; set; }
        public string Message { get; set; }
        public Brush TitleForeground { get; set; }
        public Brush ButtonBackground { get; set; }
        public BitmapImage IconSource { get; set; }

        // Constructor khởi tạo hộp thoại và cấu hình dựa theo loại thông báo
        public CustomMessageBox(Window owner, string title, string message, MessageType messageType)
        {
            InitializeComponent();

            // Gán cửa sổ cha và thiết lập DataContext cho binding
            Owner = owner;
            DataContext = this;

            // Thiết lập nội dung tiêu đề và thông điệp
            Title = title;
            Message = message;

            // Cấu hình giao diện tùy theo loại thông báo
            ConfigureAppearance(messageType);
        }

        // Cấu hình màu sắc và biểu tượng theo loại thông báo
        private void ConfigureAppearance(MessageType messageType)
        {
            switch (messageType)
            {
                case MessageType.Information:
                    TitleForeground = new SolidColorBrush(Color.FromRgb(0, 120, 215)); // Xanh dương
                    ButtonBackground = new SolidColorBrush(Color.FromRgb(0, 120, 215));
                    IconSource = CreateIconSource("pack://application:,,,/Images/info.jpg");
                    break;

                case MessageType.Error:
                    TitleForeground = new SolidColorBrush(Color.FromRgb(211, 47, 47)); // Đỏ
                    ButtonBackground = new SolidColorBrush(Color.FromRgb(211, 47, 47));
                    IconSource = CreateIconSource("pack://application:,,,/Images/error.jpg");
                    break;

                case MessageType.Warning:
                    TitleForeground = new SolidColorBrush(Color.FromRgb(255, 152, 0)); // Cam
                    ButtonBackground = new SolidColorBrush(Color.FromRgb(255, 152, 0));
                    IconSource = CreateIconSource("pack://application:,,,/Images/warning.jpg");
                    break;

                case MessageType.Success:
                    TitleForeground = new SolidColorBrush(Color.FromRgb(76, 175, 80)); // Xanh lá
                    ButtonBackground = new SolidColorBrush(Color.FromRgb(76, 175, 80));
                    IconSource = CreateIconSource("pack://application:,,,/Images/success.jpg");
                    break;
            }
        }

        // Tạo BitmapImage từ đường dẫn URI cho icon thông báo
        private BitmapImage CreateIconSource(string uriString)
        {
            try
            {
                return new BitmapImage(new Uri(uriString, UriKind.Absolute));
            }
            catch
            {
                // Trả về null nếu có lỗi khi tải hình ảnh
                return null;
            }
        }

        // Sự kiện khi người dùng nhấn nút OK -> đóng hộp thoại
        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
            Close();
        }

        // Hiển thị hộp thoại thông báo dạng "Information"
        public static void ShowInformation(Window owner, string title, string message)
        {
            var messageBox = new CustomMessageBox(owner, title, message, MessageType.Information);
            messageBox.ShowDialog();
        }

        // Hiển thị hộp thoại thông báo dạng "Error"
        public static void ShowError(Window owner, string title, string message)
        {
            var messageBox = new CustomMessageBox(owner, title, message, MessageType.Error);
            messageBox.ShowDialog();
        }

        // Hiển thị hộp thoại thông báo dạng "Warning"
        public static void ShowWarning(Window owner, string title, string message)
        {
            var messageBox = new CustomMessageBox(owner, title, message, MessageType.Warning);
            messageBox.ShowDialog();
        }

        // Hiển thị hộp thoại thông báo dạng "Success"
        public static void ShowSuccess(Window owner, string title, string message)
        {
            var messageBox = new CustomMessageBox(owner, title, message, MessageType.Success);
            messageBox.ShowDialog();
        }
    }
}
