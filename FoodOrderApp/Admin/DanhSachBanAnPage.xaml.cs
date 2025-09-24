using POSFastFood.Repositories;
using System.Windows.Controls;

namespace FoodOrderApp.Views
{
    public partial class DanhSachBanAnPage : Page
    {
        public DanhSachBanAnPage()
        {
            InitializeComponent();
            DataContext = new BanAnViewModel(new BanAnRepository());
        }
    }
}
