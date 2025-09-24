using POSFastFood.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

public class MonAnRepository
{
    private readonly string _chuoiKetNoi = ConfigurationManager.ConnectionStrings["FoodOrderDB"].ConnectionString;

    public List<MonAn> LayTatCaMonAn()
    {
        var danhSach = new List<MonAn>();
        using (SqlConnection conn = new SqlConnection(_chuoiKetNoi))
        {
            conn.Open();
            string sql = @"
                SELECT m.MaMon, m.TenMon, m.Gia, m.MoTa, m.HinhAnh, m.DonViTinh, m.SoLuongTon, m.TrangThai,
                       m.MaLoai, l.TenLoai
                FROM MonAn m
                JOIN LoaiMon l ON m.MaLoai = l.MaLoai";
            SqlCommand cmd = new SqlCommand(sql, conn);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                danhSach.Add(new MonAn
                {
                    MaMon = (int)reader["MaMon"],
                    TenMon = reader["TenMon"].ToString(),
                    Gia = Convert.ToDecimal(reader["Gia"]),
                    MoTa = reader["MoTa"]?.ToString(),
                    HinhAnh = reader["HinhAnh"]?.ToString(),
                    DonViTinh = reader["DonViTinh"]?.ToString(),
                    SoLuongTon = Convert.ToInt32(reader["SoLuongTon"]),
                    TrangThai = Convert.ToBoolean(reader["TrangThai"]),
                    MaLoai = (int)reader["MaLoai"],
                    LoaiMon = new LoaiMon
                    {
                        MaLoai = (int)reader["MaLoai"],
                        TenLoai = reader["TenLoai"].ToString()
                    }
                });
            }
        }
        return danhSach;
    }

    public void ThemMonAn(MonAn mon)
    {
        using (SqlConnection conn = new SqlConnection(_chuoiKetNoi))
        {
            conn.Open();
            string sql = @"
                INSERT INTO MonAn (TenMon, Gia, MoTa, HinhAnh, DonViTinh, SoLuongTon, TrangThai, MaLoai)
                VALUES (@TenMon, @Gia, @MoTa, @HinhAnh, @DonViTinh, @SoLuongTon, @TrangThai, @MaLoai)";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@TenMon", mon.TenMon);
            cmd.Parameters.AddWithValue("@Gia", mon.Gia);
            cmd.Parameters.AddWithValue("@MoTa", (object)mon.MoTa ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@HinhAnh", (object)mon.HinhAnh ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@DonViTinh", (object)mon.DonViTinh ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@SoLuongTon", mon.SoLuongTon);
            cmd.Parameters.AddWithValue("@TrangThai", mon.TrangThai);
            cmd.Parameters.AddWithValue("@MaLoai", mon.MaLoai);
            cmd.ExecuteNonQuery();
        }
    }

    public void CapNhatMonAn(MonAn mon)
    {
        using (SqlConnection conn = new SqlConnection(_chuoiKetNoi))
        {
            conn.Open();
            string sql = @"
                UPDATE MonAn
                SET TenMon = @TenMon, Gia = @Gia, MoTa = @MoTa, HinhAnh = @HinhAnh,
                    DonViTinh = @DonViTinh, SoLuongTon = @SoLuongTon, TrangThai = @TrangThai, MaLoai = @MaLoai
                WHERE MaMon = @MaMon";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaMon", mon.MaMon);
            cmd.Parameters.AddWithValue("@TenMon", mon.TenMon);
            cmd.Parameters.AddWithValue("@Gia", mon.Gia);
            cmd.Parameters.AddWithValue("@MoTa", (object)mon.MoTa ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@HinhAnh", (object)mon.HinhAnh ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@DonViTinh", (object)mon.DonViTinh ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@SoLuongTon", mon.SoLuongTon);
            cmd.Parameters.AddWithValue("@TrangThai", mon.TrangThai);
            cmd.Parameters.AddWithValue("@MaLoai", mon.MaLoai);
            cmd.ExecuteNonQuery();
        }
    }

    public void XoaMonAn(int maMon)
    {
        using (SqlConnection conn = new SqlConnection(_chuoiKetNoi))
        {
            conn.Open();
            string sql = "DELETE FROM MonAn WHERE MaMon = @MaMon";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaMon", maMon);
            cmd.ExecuteNonQuery();
        }
    }

    public List<LoaiMon> LayTatCaLoaiMon()
    {
        var danhSach = new List<LoaiMon>();
        using (SqlConnection conn = new SqlConnection(_chuoiKetNoi))
        {
            conn.Open();
            string sql = "SELECT MaLoai, TenLoai FROM LoaiMon";
            SqlCommand cmd = new SqlCommand(sql, conn);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                danhSach.Add(new LoaiMon
                {
                    MaLoai = (int)reader["MaLoai"],
                    TenLoai = reader["TenLoai"].ToString()
                });
            }
        }
        return danhSach;
    }

}
