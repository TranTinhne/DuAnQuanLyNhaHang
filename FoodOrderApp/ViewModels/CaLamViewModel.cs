using POSFastFood.Models;
using System.Collections.ObjectModel;
using System.ComponentModel;

public class CaLamViewModel : INotifyPropertyChanged
{
    public ObservableCollection<CaLamViec> DanhSachCa { get; set; }

    public CaLamViewModel(CaLamViecRepository repo)
    {
        DanhSachCa = new ObservableCollection<CaLamViec>(repo.LayTatCa());
    }

    public event PropertyChangedEventHandler PropertyChanged;
    protected void OnPropertyChanged(string ten) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(ten));
}
;