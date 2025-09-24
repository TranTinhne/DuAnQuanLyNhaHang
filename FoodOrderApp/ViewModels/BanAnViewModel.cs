using POSFastFood.Models;
using POSFastFood.Repositories;
using System.Collections.ObjectModel;
using System.ComponentModel;

public class BanAnViewModel : INotifyPropertyChanged
{
    public ObservableCollection<BanAn> DanhSachBanAn { get; set; }

    public BanAnViewModel(BanAnRepository repo)
    {
        DanhSachBanAn = new ObservableCollection<BanAn>(repo.LayTatCa());
    }

    public event PropertyChangedEventHandler PropertyChanged;
    protected void OnPropertyChanged(string ten)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(ten));
    }
}
