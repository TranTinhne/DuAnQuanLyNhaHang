using POSFastFood.Models;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace POSFastFood.Repositories
{
    public class KhuyenMaiRepository
    {
        private readonly string _conn;

        public KhuyenMaiRepository()
        {
            _conn = System.Configuration.ConfigurationManager.ConnectionStrings["FoodOrderDB"].ConnectionString;
        }

        public List<KhuyenMai> LayTatCa()
        {
            var result = new List<KhuyenMai>();
            using (var conn = new SqlConnection(_conn))
            {
                conn.Open();
                string sql = "SELECT * FROM KhuyenMai";
                var cmd = new SqlCommand(sql, conn);
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    result.Add(new KhuyenMai
                    {
                        MaKM = (int)reader["MaKM"],
                        TenKM = (string)reader["TenKM"],
                        GiaTriGiam = (decimal)reader["GiaTriGiam"],
                        NgayBatDau = (System.DateTime)reader["NgayBatDau"],
                        NgayKetThuc = (System.DateTime)reader["NgayKetThuc"]
                    });
                }
            }
            return result;
        }
    }
}