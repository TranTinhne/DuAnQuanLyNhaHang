using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using POSFastFood.Models;

namespace POSFastFood.Repositories
{
    public class BanAnRepository
    {
        private readonly string _conn;

        public BanAnRepository()
        {
            _conn = System.Configuration.ConfigurationManager.ConnectionStrings["FoodOrderDB"].ConnectionString;
        }

        public List<BanAn> LayTatCa()
        {
            var result = new List<BanAn>();
            using (var conn = new SqlConnection(_conn))
            {
                conn.Open();
                string sql = "SELECT * FROM BanAn";
                var cmd = new SqlCommand(sql, conn);
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    result.Add(new BanAn
                    {
                        MaBan = (int)reader["MaBan"],
                        TenBan = (string)reader["TenBan"],
                        TrangThai = (string)reader["TrangThai"]
                    });
                }
            }
            return result;
        }

        public void CapNhatTrangThai(int maBan, string trangThai)
        {
            using (var conn = new SqlConnection(_conn))
            {
                conn.Open();
                string sql = "UPDATE BanAn SET TrangThai = @TrangThai WHERE MaBan = @MaBan";
                var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@TrangThai", trangThai);
                cmd.Parameters.AddWithValue("@MaBan", maBan);
                cmd.ExecuteNonQuery();
            }
        }
    }
}