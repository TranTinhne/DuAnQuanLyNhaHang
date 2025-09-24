using POSFastFood.Models;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

public class HinhThucThanhToanRepository
{
    private readonly string _conn = ConfigurationManager.ConnectionStrings["FoodOrderDB"].ConnectionString;

    public List<HinhThucThanhToan> LayTatCa()
    {
        var ds = new List<HinhThucThanhToan>();
        using (var conn = new SqlConnection(_conn))
        {
            conn.Open();
            var cmd = new SqlCommand("SELECT * FROM HinhThucThanhToan", conn);
            var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                ds.Add(new HinhThucThanhToan
                {
                    MaHTTT = (int)reader["MaHTTT"],
                    TenHTTT = reader["TenHTTT"].ToString()
                });
            }
        }
        return ds;
    }
}
