using POSFastFood.Models;
using POSFastFood.Repositories;
using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.IO;
using QRCoder;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Media.Imaging;

namespace FoodOrderApp.ViewModels
{
    public class PaymentViewModel : ViewModelBase
    {
        private readonly HoaDonRepository _hoaDonRepository;
        private readonly BanAnRepository _banAnRepository;
        private readonly HinhThucThanhToanRepository _hinhThucThanhToanRepository;

        private const string AccountName = "TRAN TINH";
        private const string AccountNumber = "00002801204444";
        private const string BankBin = "970422"; // BIDV

        private HoaDon _currentHoaDon;
        public HoaDon CurrentHoaDon
        {
            get => _currentHoaDon;
            private set
            {
                _currentHoaDon = value;
                OnPropertyChanged(nameof(CurrentHoaDon));
            }
        }

        private BanAn _currentBanAn;
        public BanAn CurrentBanAn
        {
            get => _currentBanAn;
            private set
            {
                _currentBanAn = value;
                OnPropertyChanged(nameof(CurrentBanAn));
            }
        }

        private ObservableCollection<HinhThucThanhToan> _paymentMethods;
        public ObservableCollection<HinhThucThanhToan> PaymentMethods
        {
            get => _paymentMethods;
            set
            {
                _paymentMethods = value;
                OnPropertyChanged(nameof(PaymentMethods));
            }
        }

        private int _selectedPaymentMethodId;
        public int SelectedPaymentMethodId
        {
            get => _selectedPaymentMethodId;
            set
            {
                _selectedPaymentMethodId = value;
                OnPropertyChanged(nameof(SelectedPaymentMethodId));

                var selectedMethod = PaymentMethods?.FirstOrDefault(p => p.MaHTTT == _selectedPaymentMethodId);
                if (selectedMethod != null && selectedMethod.TenHTTT == "QR Code")
                {
                    GenerateQRCode(CurrentHoaDon.TongTien);
                }
                else
                {
                    QRCodeImage = null;
                }
            }
        }

        private BitmapImage _qrCodeImage;
        public BitmapImage QRCodeImage
        {
            get => _qrCodeImage;
            set
            {
                _qrCodeImage = value;
                OnPropertyChanged(nameof(QRCodeImage));
            }
        }

        public PaymentViewModel(HoaDonRepository hoaDonRepository, BanAnRepository banAnRepository, int hoaDonId)
        {
            _hoaDonRepository = hoaDonRepository ?? throw new ArgumentNullException(nameof(hoaDonRepository));
            _banAnRepository = banAnRepository ?? throw new ArgumentNullException(nameof(banAnRepository));
            _hinhThucThanhToanRepository = new HinhThucThanhToanRepository();

            var hoaDon = _hoaDonRepository.GetAllHoaDon().Find(hd => hd.MaHD == hoaDonId)
                ?? throw new ArgumentException($"Hóa đơn với ID {hoaDonId} không tồn tại.");
            CurrentHoaDon = hoaDon;

            var banAn = _banAnRepository.LayTatCa().Find(b => b.MaBan == hoaDon.MaBan)
                ?? throw new ArgumentException($"Bàn với ID {hoaDon.MaBan} không tồn tại.");
            CurrentBanAn = banAn;

            PaymentMethods = new ObservableCollection<HinhThucThanhToan>(_hinhThucThanhToanRepository.LayTatCa());
            SelectedPaymentMethodId = PaymentMethods.Any() ? PaymentMethods[0].MaHTTT : 0;
        }

        public void GenerateQRCode(decimal amount)
        {
            try
            {
                if (amount <= 0)
                {
                    System.Diagnostics.Debug.WriteLine($"Lỗi: Số tiền không hợp lệ: {amount}");
                    throw new ArgumentException("Số tiền phải lớn hơn 0.");
                }

                System.Diagnostics.Debug.WriteLine($"Tạo QR Code với số tiền: {amount}");
                string payload = GenerateVietQRPayload(BankBin, AccountNumber, AccountName, (long)amount, "Thanh toan hoa don");
                System.Diagnostics.Debug.WriteLine($"Payload QR: {payload}");

                using (var qrGenerator = new QRCodeGenerator())
                using (var qrData = qrGenerator.CreateQrCode(payload, QRCodeGenerator.ECCLevel.Q))
                using (var qrCode = new QRCode(qrData))
                using (var bitmap = qrCode.GetGraphic(20))
                {
                    QRCodeImage = ConvertBitmapToBitmapImage(bitmap);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Lỗi khi tạo QR Code: {ex.Message}");
                QRCodeImage = null;
                throw;
            }
        }

        private string GenerateVietQRPayload(string bankBin, string accountNumber, string accountName, long amount, string description)
        {
            accountName = RemoveDiacritics(accountName).ToUpper();

            // Merchant Account Info (ID 38)
            string merchantAccountInfoTemplate = "0010A0000007270106";
            string bankInfo = $"01{bankBin.Length:D2}{bankBin}02{accountNumber.Length:D2}{accountNumber}";
            string merchantAccountInfoValue = merchantAccountInfoTemplate + bankInfo;
            string merchantAccountInfo = $"38{merchantAccountInfoValue.Length:D2}{merchantAccountInfoValue}";

            // Amount (ID 54)
            string amountStr = amount.ToString("D");
            string amountField = $"54{amountStr.Length:D2}{amountStr}";

            // Country Code (ID 58)
            string countryField = "5802VN";

            // Currency Code (ID 53)
            string currencyField = "5303704"; // VND

            // Merchant Name (ID 59)
            string accountNameField = $"59{accountName.Length:D2}{accountName}";

            // Transaction Purpose (ID 62)
            description = RemoveDiacritics(description);
            string transactionPurpose = $"08{description.Length:D2}{description}";
            string additionalDataField = $"62{transactionPurpose.Length:D2}{transactionPurpose}";

            // Build payload
            string payload =
                "000201" +          // Version
                "010212" +          // Dynamic QR
                merchantAccountInfo +
                currencyField +
                amountField +
                countryField +
                accountNameField +
                additionalDataField +
                "6304";            // CRC placeholder

            string crc = GetCRC16(payload);
            return payload + crc;
        }

        private string GetCRC16(string input)
        {
            byte[] bytes = Encoding.ASCII.GetBytes(input);
            ushort crc = 0xFFFF;

            for (int i = 0; i < bytes.Length; i++)
            {
                crc ^= (ushort)(bytes[i] << 8);
                for (int j = 0; j < 8; j++)
                {
                    if ((crc & 0x8000) != 0)
                        crc = (ushort)((crc << 1) ^ 0x1021);
                    else
                        crc <<= 1;
                }
            }

            return crc.ToString("X4");
        }

        private string RemoveDiacritics(string text)
        {
            var normalized = text.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();
            foreach (var c in normalized)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                    sb.Append(c);
            }
            return sb.ToString().Normalize(NormalizationForm.FormC);
        }

        private BitmapImage ConvertBitmapToBitmapImage(Bitmap bitmap)
        {
            using (var memory = new MemoryStream())
            {
                bitmap.Save(memory, ImageFormat.Png);
                memory.Position = 0;
                var bitmapImage = new BitmapImage();
                bitmapImage.BeginInit();
                bitmapImage.StreamSource = memory;
                bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
                bitmapImage.EndInit();
                bitmapImage.Freeze();
                return bitmapImage;
            }
        }

        public void ProcessPayment()
        {
            try
            {
                if (SelectedPaymentMethodId == 0)
                    throw new InvalidOperationException("Vui lòng chọn phương thức thanh toán.");

                var selectedMethod = PaymentMethods.FirstOrDefault(p => p.MaHTTT == SelectedPaymentMethodId);
                if (selectedMethod?.TenHTTT == "QR Code" && QRCodeImage == null)
                    throw new InvalidOperationException("Mã QR chưa được tạo. Vui lòng thử lại.");

                CurrentHoaDon.MaHTTT = SelectedPaymentMethodId;
                CurrentHoaDon.TrangThai = "Đã thanh toán";
                _hoaDonRepository.UpdateHoaDon(CurrentHoaDon);

                CurrentBanAn.TrangThai = "Trống";
                _banAnRepository.CapNhatTrangThai(CurrentBanAn.MaBan, CurrentBanAn.TrangThai);

                System.Diagnostics.Debug.WriteLine("Thanh toán thành công.");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Lỗi khi xử lý thanh toán: {ex.Message}");
                throw;
            }
        }
    }
}