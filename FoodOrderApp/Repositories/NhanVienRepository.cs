using BCrypt.Net;
using POSFastFood.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

public class NhanVienRepository
{
    private readonly string _chuoiKetNoi = ConfigurationManager.ConnectionStrings["FoodOrderDB"].ConnectionString;

    public List<NhanVien> LayTatCa()
    {
        var danhSach = new List<NhanVien>();
        using (var conn = new SqlConnection(_chuoiKetNoi))
        {
            conn.Open();
            string query = "SELECT * FROM NhanVien";
            using (var cmd = new SqlCommand(query, conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    danhSach.Add(new NhanVien
                    {
                        MaNV = (int)reader["MaNV"],
                        HoTen = reader["HoTen"]?.ToString(),
                        TenDangNhap = reader["TenDangNhap"]?.ToString(),
                        MatKhau = reader["MatKhau"]?.ToString(), // Hashed password
                        VaiTro = reader["VaiTro"]?.ToString(),
                        SoDienThoai = reader["SoDienThoai"]?.ToString(),
                        TrangThai = reader["TrangThai"] != DBNull.Value ? (bool)reader["TrangThai"] : true
                    });
                }
            }
        }
        return danhSach;
    }

    public NhanVien LayTheoId(int maNV)
    {
        using (var conn = new SqlConnection(_chuoiKetNoi))
        {
            conn.Open();
            string query = "SELECT * FROM NhanVien WHERE MaNV = @MaNV";
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@MaNV", SqlDbType.Int).Value = maNV;
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new NhanVien
                        {
                            MaNV = (int)reader["MaNV"],
                            HoTen = reader["HoTen"]?.ToString(),
                            TenDangNhap = reader["TenDangNhap"]?.ToString(),
                            MatKhau = reader["MatKhau"]?.ToString(),
                            VaiTro = reader["VaiTro"]?.ToString(),
                            SoDienThoai = reader["SoDienThoai"]?.ToString(),
                            TrangThai = reader["TrangThai"] != DBNull.Value ? (bool)reader["TrangThai"] : true
                        };
                    }
                }
            }
        }
        return null;
    }

    public NhanVien LayTheoTenDangNhap(string tenDangNhap)
    {
        using (var conn = new SqlConnection(_chuoiKetNoi))
        {
            conn.Open();
            string query = "SELECT * FROM NhanVien WHERE TenDangNhap = @TenDangNhap";
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@TenDangNhap", SqlDbType.NVarChar).Value = tenDangNhap ?? (object)DBNull.Value;
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new NhanVien
                        {
                            MaNV = (int)reader["MaNV"],
                            HoTen = reader["HoTen"]?.ToString(),
                            TenDangNhap = reader["TenDangNhap"]?.ToString(),
                            MatKhau = reader["MatKhau"]?.ToString(),
                            VaiTro = reader["VaiTro"]?.ToString(),
                            SoDienThoai = reader["SoDienThoai"]?.ToString(),
                            TrangThai = reader["TrangThai"] != DBNull.Value ? (bool)reader["TrangThai"] : true
                        };
                    }
                }
            }
        }
        return null;
    }

    public bool KiemTraTenDangNhapTonTai(string tenDangNhap, int? maNVLoaiTru = null)
    {
        using (var conn = new SqlConnection(_chuoiKetNoi))
        {
            conn.Open();
            string query = "SELECT COUNT(*) FROM NhanVien WHERE TenDangNhap = @TenDangNhap";
            if (maNVLoaiTru.HasValue)
            {
                query += " AND MaNV != @MaNVLoaiTru";
            }

            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@TenDangNhap", SqlDbType.NVarChar).Value = tenDangNhap ?? (object)DBNull.Value;
                if (maNVLoaiTru.HasValue)
                {
                    cmd.Parameters.Add("@MaNVLoaiTru", SqlDbType.Int).Value = maNVLoaiTru.Value;
                }
                return (int)cmd.ExecuteScalar() > 0;
            }
        }
    }

    public bool XacThucDangNhap(string tenDangNhap, string matKhau)
    {
        var nhanVien = LayTheoTenDangNhap(tenDangNhap);
        if (nhanVien == null || !nhanVien.TrangThai || string.IsNullOrEmpty(nhanVien.MatKhau))
        {
            return false;
        }

        try
        {
            return BCrypt.Net.BCrypt.Verify(matKhau, nhanVien.MatKhau);
        }
        catch
        {
            return false;
        }
    }

    public int ThemNhanVien(NhanVien nhanVien)
    {
        if (string.IsNullOrWhiteSpace(nhanVien.HoTen) || string.IsNullOrWhiteSpace(nhanVien.TenDangNhap))
        {
            throw new ArgumentException("Họ tên và tên đăng nhập là bắt buộc.");
        }

        if (KiemTraTenDangNhapTonTai(nhanVien.TenDangNhap))
        {
            throw new InvalidOperationException("Tên đăng nhập đã tồn tại.");
        }

        using (var conn = new SqlConnection(_chuoiKetNoi))
        {
            conn.Open();
            string sql = @"
                INSERT INTO NhanVien (HoTen, TenDangNhap, MatKhau, VaiTro, SoDienThoai, TrangThai)
                VALUES (@HoTen, @TenDangNhap, @MatKhau, @VaiTro, @SoDienThoai, @TrangThai);
                SELECT SCOPE_IDENTITY();";

            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@HoTen", SqlDbType.NVarChar).Value = nhanVien.HoTen;
                cmd.Parameters.Add("@TenDangNhap", SqlDbType.NVarChar).Value = nhanVien.TenDangNhap;
                cmd.Parameters.Add("@MatKhau", SqlDbType.NVarChar).Value = !string.IsNullOrEmpty(nhanVien.MatKhau)
                    ? BCrypt.Net.BCrypt.HashPassword(nhanVien.MatKhau) : (object)DBNull.Value;
                cmd.Parameters.Add("@VaiTro", SqlDbType.NVarChar).Value = nhanVien.VaiTro ?? (object)DBNull.Value;
                cmd.Parameters.Add("@SoDienThoai", SqlDbType.NVarChar).Value = nhanVien.SoDienThoai ?? (object)DBNull.Value;
                cmd.Parameters.Add("@TrangThai", SqlDbType.Bit).Value = nhanVien.TrangThai;

                var result = cmd.ExecuteScalar();
                nhanVien.MaNV = Convert.ToInt32(result);
                return nhanVien.MaNV;
            }
        }
    }

    public void CapNhatNhanVien(NhanVien nhanVien)
    {
        if (string.IsNullOrWhiteSpace(nhanVien.HoTen) || string.IsNullOrWhiteSpace(nhanVien.TenDangNhap))
        {
            throw new ArgumentException("Họ tên và tên đăng nhập là bắt buộc.");
        }

        if (KiemTraTenDangNhapTonTai(nhanVien.TenDangNhap, nhanVien.MaNV))
        {
            throw new InvalidOperationException("Tên đăng nhập đã tồn tại.");
        }

        using (var conn = new SqlConnection(_chuoiKetNoi))
        {
            conn.Open();
            var currentEmployee = LayTheoId(nhanVien.MaNV);
            if (currentEmployee == null)
            {
                throw new InvalidOperationException("Nhân viên không tồn tại.");
            }

            string sql = !string.IsNullOrEmpty(nhanVien.MatKhau) ? @"
                UPDATE NhanVien
                SET HoTen = @HoTen, TenDangNhap = @TenDangNhap, MatKhau = @MatKhau, 
                    VaiTro = @VaiTro, SoDienThoai = @SoDienThoai, TrangThai = @TrangThai
                WHERE MaNV = @MaNV" : @"
                UPDATE NhanVien
                SET HoTen = @HoTen, TenDangNhap = @TenDangNhap, 
                    VaiTro = @VaiTro, SoDienThoai = @SoDienThoai, TrangThai = @TrangThai
                WHERE MaNV = @MaNV";

            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MaNV", SqlDbType.Int).Value = nhanVien.MaNV;
                cmd.Parameters.Add("@HoTen", SqlDbType.NVarChar).Value = nhanVien.HoTen;
                cmd.Parameters.Add("@TenDangNhap", SqlDbType.NVarChar).Value = nhanVien.TenDangNhap;
                if (!string.IsNullOrEmpty(nhanVien.MatKhau))
                {
                    cmd.Parameters.Add("@MatKhau", SqlDbType.NVarChar).Value = BCrypt.Net.BCrypt.HashPassword(nhanVien.MatKhau);
                }
                cmd.Parameters.Add("@VaiTro", SqlDbType.NVarChar).Value = nhanVien.VaiTro ?? (object)DBNull.Value;
                cmd.Parameters.Add("@SoDienThoai", SqlDbType.NVarChar).Value = nhanVien.SoDienThoai ?? (object)DBNull.Value;
                cmd.Parameters.Add("@TrangThai", SqlDbType.Bit).Value = nhanVien.TrangThai;

                cmd.ExecuteNonQuery();
            }
        }
    }

    public void XoaNhanVien(int maNV)
    {
        using (var conn = new SqlConnection(_chuoiKetNoi))
        {
            conn.Open();
            string checkSql = "SELECT COUNT(*) FROM HoaDon WHERE MaNV = @MaNV";
            using (var checkCmd = new SqlCommand(checkSql, conn))
            {
                checkCmd.Parameters.Add("@MaNV", SqlDbType.Int).Value = maNV;
                int orderCount = (int)checkCmd.ExecuteScalar();

                if (orderCount > 0)
                {
                    throw new InvalidOperationException("Không thể xóa nhân viên đã có đơn hàng. Hãy vô hiệu hóa thay vì xóa.");
                }
            }

            string sql = "DELETE FROM NhanVien WHERE MaNV = @MaNV";
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MaNV", SqlDbType.Int).Value = maNV;
                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected == 0)
                {
                    throw new InvalidOperationException("Nhân viên không tồn tại.");
                }
            }
        }
    }

    public void VoHieuHoaNhanVien(int maNV)
    {
        using (var conn = new SqlConnection(_chuoiKetNoi))
        {
            conn.Open();
            string sql = "UPDATE NhanVien SET TrangThai = 0 WHERE MaNV = @MaNV";
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MaNV", SqlDbType.Int).Value = maNV;
                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected == 0)
                {
                    throw new InvalidOperationException("Nhân viên không tồn tại.");
                }
            }
        }
    }
}