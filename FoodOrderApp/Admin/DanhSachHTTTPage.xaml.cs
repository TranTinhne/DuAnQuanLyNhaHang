using System.Windows.Controls;

namespace FoodOrderApp.Views
{
    public partial class DanhSachHTTTPage : Page
    {
        public DanhSachHTTTPage()
        {
            InitializeComponent();
            var repo = new HinhThucThanhToanRepository();
            DataContext = repo.LayTatCa();
        }
    }
}
