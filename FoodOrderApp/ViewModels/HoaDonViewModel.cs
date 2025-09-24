using POSFastFood.Models;
using POSFastFood.Repositories;
using System.Collections.ObjectModel;
using System.ComponentModel;

public class HoaDonViewModel : INotifyPropertyChanged
{
    public ObservableCollection<HoaDon> DanhSachHoaDon { get; set; }

    public HoaDonViewModel(HoaDonRepository repo)
    {
        DanhSachHoaDon = new ObservableCollection<HoaDon>(repo.GetAllHoaDon());
    }

    public event PropertyChangedEventHandler PropertyChanged;
    protected void OnPropertyChanged(string ten) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(ten));
}
