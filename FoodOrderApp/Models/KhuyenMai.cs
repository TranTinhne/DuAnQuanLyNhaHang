using System;

namespace POSFastFood.Models
{
    public class KhuyenMai
    {
        public int MaKM { get; set; }
        public string TenKM { get; set; }
        public decimal GiaTriGiam { get; set; }
        public DateTime NgayBatDau { get; set; }
        public DateTime NgayKetThuc { get; set; }
        public bool IsActive => DateTime.Today >= NgayBatDau && DateTime.Today <= NgayKetThuc;
    }
}