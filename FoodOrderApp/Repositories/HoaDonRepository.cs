
using POSFastFood.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;

namespace POSFastFood.Repositories
{
    public class HoaDonRepository
    {
        private readonly string _conn = ConfigurationManager.ConnectionStrings["FoodOrderDB"].ConnectionString;

        // Tạo hóa đơn mới
        public HoaDon CreateHoaDon(int maBan)
        {
            string sql = @"INSERT INTO HoaDon (MaBan, MaNV, NgayLap, TongTien, ThueVAT, MaKM, MaCa, MaHTTT, TrangThai, KieuDon)
                           OUTPUT INSERTED.MaHD
                           VALUES (@MaBan, NULL, GETDATE(), 0, 0, NULL, NULL, NULL, N'Chưa thanh toán', NULL)";
            using (var conn = new SqlConnection(_conn))
            {
                conn.Open();
                var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaBan", maBan);
                int maHD = (int)cmd.ExecuteScalar();
                return new HoaDon
                {
                    MaHD = maHD,
                    MaBan = maBan,
                    NgayLap = DateTime.Now,
                    TongTien = 0,
                    ThueVAT = 0,
                    TrangThai = "Chưa thanh toán",
                    ChiTietHoaDons = new ObservableCollection<ChiTietHoaDon>()
                };
            }
        }

        // Thêm món vào hóa đơn
        public void AddChiTietHoaDon(int maHD, int maMon, int soLuong, decimal donGia)
        {
            try
            {
                using (var conn = new SqlConnection(_conn))
                {
                    conn.Open();
                    string sql = @"INSERT INTO ChiTietHoaDon (MaHD, MaMon, SoLuong, DonGia)
                           VALUES (@MaHD, @MaMon, @SoLuong, @DonGia)";
                    var cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@MaHD", maHD);
                    cmd.Parameters.AddWithValue("@MaMon", maMon);
                    cmd.Parameters.AddWithValue("@SoLuong", soLuong);
                    cmd.Parameters.AddWithValue("@DonGia", donGia);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                throw new Exception($"Lỗi cơ sở dữ liệu khi thêm chi tiết hóa đơn: {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi thêm chi tiết hóa đơn: {ex.Message}", ex);
            }
        }

        // Lấy chi tiết hóa đơn
        public List<ChiTietHoaDon> GetChiTietHoaDon(int maHD)
        {
            var list = new List<ChiTietHoaDon>();
            string sql = @"SELECT cthd.MaHD, cthd.MaMon, cthd.SoLuong, cthd.DonGia, m.TenMon, m.Gia
                           FROM ChiTietHoaDon cthd
                           JOIN MonAn m ON cthd.MaMon = m.MaMon
                           WHERE cthd.MaHD = @MaHD";
            using (var conn = new SqlConnection(_conn))
            {
                conn.Open();
                var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaHD", maHD);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new ChiTietHoaDon
                        {
                            MaHD = (int)reader["MaHD"],
                            MaMon = (int)reader["MaMon"],
                            SoLuong = (int)reader["SoLuong"],
                            DonGia = (decimal)reader["DonGia"],
                            MonAn = new MonAn
                            {
                                MaMon = (int)reader["MaMon"],
                                TenMon = reader["TenMon"].ToString(),
                                Gia = (decimal)reader["Gia"]
                            }
                        });
                    }
                }
            }
            return list;
        }

        // Lấy hóa đơn theo bàn chưa thanh toán
        public List<HoaDon> GetHoaDonByBan(int maBan)
        {
            var list = new List<HoaDon>();
            string sql = @"SELECT * FROM HoaDon WHERE MaBan = @MaBan AND TrangThai = N'Chưa thanh toán'";
            using (var conn = new SqlConnection(_conn))
            {
                conn.Open();
                var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaBan", maBan);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var maHD = (int)reader["MaHD"];
                        var hoaDon = new HoaDon
                        {
                            MaHD = maHD,
                            MaBan = (int)reader["MaBan"],
                            MaNV = reader["MaNV"] == DBNull.Value ? 0 : (int)reader["MaNV"],
                            NgayLap = (DateTime)reader["NgayLap"],
                            TongTien = (decimal)reader["TongTien"],
                            ThueVAT = (decimal)reader["ThueVAT"],
                            MaKM = reader["MaKM"] == DBNull.Value ? null : (int?)reader["MaKM"],
                            MaCa = reader["MaCa"] == DBNull.Value ? 0 : (int)reader["MaCa"],
                            MaHTTT = reader["MaHTTT"] == DBNull.Value ? 0 : (int)reader["MaHTTT"],
                            TrangThai = reader["TrangThai"].ToString(),
                            KieuDon = reader["KieuDon"] == DBNull.Value ? null : reader["KieuDon"].ToString(),
                            ChiTietHoaDons = new ObservableCollection<ChiTietHoaDon>(GetChiTietHoaDon(maHD))
                        };
                        if (hoaDon.ChiTietHoaDons.Any())
                            list.Add(hoaDon);
                    }
                }
            }
            return list;
        }

        // Lấy hóa đơn theo mã
        public HoaDon GetHoaDonById(int maHD)
        {
            string sql = @"SELECT * FROM HoaDon WHERE MaHD = @MaHD";
            using (var conn = new SqlConnection(_conn))
            {
                conn.Open();
                var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaHD", maHD);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new HoaDon
                        {
                            MaHD = (int)reader["MaHD"],
                            MaBan = (int)reader["MaBan"],
                            MaNV = reader["MaNV"] == DBNull.Value ? 0 : (int)reader["MaNV"],
                            NgayLap = (DateTime)reader["NgayLap"],
                            TongTien = (decimal)reader["TongTien"],
                            ThueVAT = (decimal)reader["ThueVAT"],
                            MaKM = reader["MaKM"] == DBNull.Value ? null : (int?)reader["MaKM"],
                            MaCa = reader["MaCa"] == DBNull.Value ? 0 : (int)reader["MaCa"],
                            MaHTTT = reader["MaHTTT"] == DBNull.Value ? 0 : (int)reader["MaHTTT"],
                            TrangThai = reader["TrangThai"].ToString(),
                            KieuDon = reader["KieuDon"] == DBNull.Value ? null : reader["KieuDon"].ToString(),
                            ChiTietHoaDons = new ObservableCollection<ChiTietHoaDon>(GetChiTietHoaDon(maHD))
                        };
                    }
                }
            }
            return null;
        }

        // Lấy tất cả hóa đơn
        public List<HoaDon> GetAllHoaDon()
        {
            var list = new List<HoaDon>();
            string sql = @"SELECT * FROM HoaDon";
            using (var conn = new SqlConnection(_conn))
            {
                conn.Open();
                var cmd = new SqlCommand(sql, conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var maHD = (int)reader["MaHD"];
                        var hoaDon = new HoaDon
                        {
                            MaHD = maHD,
                            MaBan = (int)reader["MaBan"],
                            MaNV = reader["MaNV"] == DBNull.Value ? 0 : (int)reader["MaNV"],
                            NgayLap = (DateTime)reader["NgayLap"],
                            TongTien = (decimal)reader["TongTien"],
                            ThueVAT = (decimal)reader["ThueVAT"],
                            MaKM = reader["MaKM"] == DBNull.Value ? null : (int?)reader["MaKM"],
                            MaCa = reader["MaCa"] == DBNull.Value ? 0 : (int)reader["MaCa"],
                            MaHTTT = reader["MaHTTT"] == DBNull.Value ? 0 : (int)reader["MaHTTT"],
                            TrangThai = reader["TrangThai"].ToString(),
                            KieuDon = reader["KieuDon"] == DBNull.Value ? null : reader["KieuDon"].ToString(),
                            ChiTietHoaDons = new ObservableCollection<ChiTietHoaDon>(GetChiTietHoaDon(maHD))
                        };
                        list.Add(hoaDon);
                    }
                }
            }
            return list;
        }

        // Cập nhật hóa đơn và chi tiết hóa đơn
        public void UpdateHoaDon(HoaDon hoaDon)
        {
            try
            {
                // Cập nhật chi tiết hóa đơn
                foreach (var item in hoaDon.ChiTietHoaDons.ToList())
                {
                    string sql = item.SoLuong > 0
                        ? @"
                    MERGE INTO ChiTietHoaDon AS target
                    USING (SELECT @MaHD AS MaHD, @MaMon AS MaMon, @SoLuong AS SoLuong, @DonGia AS DonGia) AS source
                    ON target.MaHD = source.MaHD AND target.MaMon = source.MaMon
                    WHEN MATCHED THEN UPDATE SET SoLuong = source.SoLuong, DonGia = source.DonGia
                    WHEN NOT MATCHED THEN INSERT (MaHD, MaMon, SoLuong, DonGia) VALUES (source.MaHD, source.MaMon, source.SoLuong, source.DonGia);"
                        : "DELETE FROM ChiTietHoaDon WHERE MaHD = @MaHD AND MaMon = @MaMon";

                    using (var conn = new SqlConnection(_conn))
                    {
                        conn.Open();
                        var cmd = new SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@MaHD", hoaDon.MaHD);
                        cmd.Parameters.AddWithValue("@MaMon", item.MaMon);
                        cmd.Parameters.AddWithValue("@SoLuong", item.SoLuong);
                        cmd.Parameters.AddWithValue("@DonGia", item.DonGia);
                        cmd.ExecuteNonQuery();
                    }
                }

                // Xóa các món không còn trong danh sách
                string deleteUnusedSql = @"
            DELETE FROM ChiTietHoaDon
            WHERE MaHD = @MaHD
            AND MaMon NOT IN (" +
                    string.Join(",", hoaDon.ChiTietHoaDons.Select(i => i.MaMon).DefaultIfEmpty(0)) + ")";
                using (var conn = new SqlConnection(_conn))
                {
                    conn.Open();
                    var cmd = new SqlCommand(deleteUnusedSql, conn);
                    cmd.Parameters.AddWithValue("@MaHD", hoaDon.MaHD);
                    cmd.ExecuteNonQuery();
                }

                // Cập nhật trạng thái và tổng tiền hóa đơn
                var hinhThucTTs = new HinhThucThanhToanRepository().LayTatCa();
                bool isValidMaHTTT = hinhThucTTs.Any(ht => ht.MaHTTT == hoaDon.MaHTTT);
                string updateHoaDonSql = isValidMaHTTT && hoaDon.MaHTTT != 0
                    ? @"UPDATE HoaDon SET TrangThai = @TrangThai, TongTien = @TongTien, ThueVAT = @ThueVAT, MaHTTT = @MaHTTT WHERE MaHD = @MaHD"
                    : @"UPDATE HoaDon SET TrangThai = @TrangThai, TongTien = @TongTien, ThueVAT = @ThueVAT, MaHTTT = NULL WHERE MaHD = @MaHD";

                using (var conn = new SqlConnection(_conn))
                {
                    conn.Open();
                    var cmd = new SqlCommand(updateHoaDonSql, conn);
                    cmd.Parameters.AddWithValue("@TrangThai", hoaDon.TrangThai ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@TongTien", hoaDon.TongTien);
                    cmd.Parameters.AddWithValue("@ThueVAT", hoaDon.ThueVAT);
                    if (isValidMaHTTT && hoaDon.MaHTTT != 0)
                    {
                        cmd.Parameters.AddWithValue("@MaHTTT", hoaDon.MaHTTT);
                    }
                    cmd.Parameters.AddWithValue("@MaHD", hoaDon.MaHD);
                    cmd.ExecuteNonQuery();
                    System.Diagnostics.Debug.WriteLine($"Updated HoaDon: MaHD = {hoaDon.MaHD}, TongTien = {hoaDon.TongTien}");
                }

                // Xóa hóa đơn nếu không còn món và đã thanh toán
                if (!hoaDon.ChiTietHoaDons.Any() && hoaDon.TrangThai == "Đã thanh toán")
                {
                    string deleteChiTietSql = "DELETE FROM ChiTietHoaDon WHERE MaHD = @MaHD";
                    using (var conn = new SqlConnection(_conn))
                    {
                        conn.Open();
                        var cmd = new SqlCommand(deleteChiTietSql, conn);
                        cmd.Parameters.AddWithValue("@MaHD", hoaDon.MaHD);
                        cmd.ExecuteNonQuery();
                    }

                    string deleteHoaDonSql = "DELETE FROM HoaDon WHERE MaHD = @MaHD";
                    using (var conn = new SqlConnection(_conn))
                    {
                        conn.Open();
                        var cmd = new SqlCommand(deleteHoaDonSql, conn);
                        cmd.Parameters.AddWithValue("@MaHD", hoaDon.MaHD);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Debug.WriteLine($"SQL Error in UpdateHoaDon: {ex.Message}");
                throw new Exception($"Lỗi khi cập nhật hóa đơn: {ex.Message}", ex);
            }
        }

        // Lịch sử hóa đơn theo bàn
        public List<HoaDon> GetLichSuBan(int maBan)
        {
            var list = new List<HoaDon>();
            string sql = @"SELECT * FROM HoaDon WHERE MaBan = @MaBan";
            using (var conn = new SqlConnection(_conn))
            {
                conn.Open();
                var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaBan", maBan);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var maHD = (int)reader["MaHD"];
                        var hoaDon = new HoaDon
                        {
                            MaHD = maHD,
                            MaBan = (int)reader["MaBan"],
                            MaNV = reader["MaNV"] == DBNull.Value ? 0 : (int)reader["MaNV"],
                            NgayLap = (DateTime)reader["NgayLap"],
                            TongTien = (decimal)reader["TongTien"],
                            ThueVAT = (decimal)reader["ThueVAT"],
                            MaKM = reader["MaKM"] == DBNull.Value ? null : (int?)reader["MaKM"],
                            MaCa = reader["MaCa"] == DBNull.Value ? 0 : (int)reader["MaCa"],
                            MaHTTT = reader["MaHTTT"] == DBNull.Value ? 0 : (int)reader["MaHTTT"],
                            TrangThai = reader["TrangThai"].ToString(),
                            KieuDon = reader["KieuDon"] == DBNull.Value ? null : reader["KieuDon"].ToString(),
                            ChiTietHoaDons = new ObservableCollection<ChiTietHoaDon>(GetChiTietHoaDon(maHD))
                        };
                        list.Add(hoaDon);
                    }
                }
            }
            return list;
        }

        // Thống kê doanh thu theo loại món ăn
        public Dictionary<string, decimal> GetDoanhThuTheoLoaiMon(DateTime startDate, DateTime endDate)
        {
            var result = new Dictionary<string, decimal>();
            string sql = @"
                SELECT lm.TenLoai, SUM(cthd.SoLuong * cthd.DonGia) AS TongTien
                FROM HoaDon hd
                JOIN ChiTietHoaDon cthd ON hd.MaHD = cthd.MaHD
                JOIN MonAn m ON cthd.MaMon = m.MaMon
                JOIN LoaiMon lm ON m.MaLoai = lm.MaLoai
                WHERE hd.TrangThai = N'Đã thanh toán' AND hd.NgayLap BETWEEN @startDate AND @endDate
                GROUP BY lm.TenLoai";
            using (var conn = new SqlConnection(_conn))
            {
                conn.Open();
                var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@startDate", startDate);
                cmd.Parameters.AddWithValue("@endDate", endDate);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        result[reader["TenLoai"].ToString()] = (decimal)reader["TongTien"];
                    }
                }
            }
            return result;
        }
    }
}
