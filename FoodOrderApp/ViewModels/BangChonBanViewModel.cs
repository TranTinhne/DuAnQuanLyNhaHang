using POSFastFood.Models;
using POSFastFood.Repositories;
using System.Collections.ObjectModel;
using System.Windows.Input;
using System.Windows;

namespace FoodOrderApp.ViewModels
{
    public class BangChonBanViewModel : ViewModelBase
    {
        private readonly BanAnRepository _banAnRepository;
        private readonly HoaDonRepository _hoaDonRepository;
        private ObservableCollection<BanAn> _banAns;

        public ObservableCollection<BanAn> BanAns
        {
            get => _banAns;
            set
            {
                _banAns = value;
                OnPropertyChanged(nameof(BanAns));
            }
        }

        public ICommand SelectTableCommand { get; }

        public BangChonBanViewModel(BanAnRepository banAnRepository, HoaDonRepository hoaDonRepository)
        {
            _banAnRepository = banAnRepository;
            _hoaDonRepository = hoaDonRepository;
            BanAns = new ObservableCollection<BanAn>(_banAnRepository.LayTatCa());
            SelectTableCommand = new RelayCommand<int>(SelectTable);
        }

        private void SelectTable(int maBan)
        {
            var mainWindow = Application.Current.MainWindow as MainWindow;
            mainWindow?.NavigateToPayment(maBan);
        }

        public void RefreshTables()
        {
            BanAns.Clear();
            foreach (var ban in _banAnRepository.LayTatCa())
            {
                BanAns.Add(ban);
            }
        }
    }
}
