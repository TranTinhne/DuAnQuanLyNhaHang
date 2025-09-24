using POSFastFood.Repositories;
using System.Windows.Controls;

namespace FoodOrderApp.Views
{
    public partial class DanhSachHoaDonPage : Page
    {
        public DanhSachHoaDonPage()
        {
            InitializeComponent();
            DataContext = new HoaDonViewModel(new HoaDonRepository());
        }
    }
}
