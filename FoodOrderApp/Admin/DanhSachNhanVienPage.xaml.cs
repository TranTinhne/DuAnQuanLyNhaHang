using System.Windows.Controls;

namespace FoodOrderApp.Views
{
    public partial class DanhSachNhanVienPage : Page
    {
        public DanhSachNhanVienPage()
        {
            InitializeComponent();
            DataContext = new NhanVienViewModel(new NhanVienRepository());
        }
    }
}