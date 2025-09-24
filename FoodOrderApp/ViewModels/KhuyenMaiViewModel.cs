using POSFastFood.Models;
using POSFastFood.Repositories;
using System.Collections.ObjectModel;
using System.ComponentModel;

public class KhuyenMaiViewModel : INotifyPropertyChanged
{
    public ObservableCollection<KhuyenMai> DanhSachKhuyenMai { get; set; }

    public KhuyenMaiViewModel(KhuyenMaiRepository repo)
    {
        DanhSachKhuyenMai = new ObservableCollection<KhuyenMai>(repo.LayTatCa());
    }

    public event PropertyChangedEventHandler PropertyChanged;
    protected void OnPropertyChanged(string ten) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(ten));
}
