using System.Windows.Controls;

namespace FoodOrderApp.Views
{
    public partial class DanhSachCaLamPage : Page
    {
        public DanhSachCaLamPage()
        {
            InitializeComponent();
            DataContext = new CaLamViewModel(new CaLamViecRepository());
        }
    }
}
