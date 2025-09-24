using POSFastFood.Repositories;
using System.Windows.Controls;

namespace FoodOrderApp.Views
{
    public partial class DanhSachKhuyenMaiPage : Page
    {
        public DanhSachKhuyenMaiPage()
        {
            InitializeComponent();
            DataContext = new KhuyenMaiViewModel(new KhuyenMaiRepository());
        }
    }
}
