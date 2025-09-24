using POSFastFood.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

public class CaLamViecRepository
{
    private readonly string _conn = ConfigurationManager.ConnectionStrings["FoodOrderDB"].ConnectionString;

    public List<CaLamViec> LayTatCa()
    {
        var ds = new List<CaLamViec>();
        using (var conn = new SqlConnection(_conn))
        {
            conn.Open();
            string sql = "SELECT * FROM CaLamViec";
            var cmd = new SqlCommand(sql, conn);
            var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                ds.Add(new CaLamViec
                {
                    MaCa = (int)reader["MaCa"],
                    GioBatDau = (TimeSpan)reader["GioBatDau"],
                    GioKetThuc = (TimeSpan)reader["GioKetThuc"]
                });
            }
        }
        return ds;
    }
}
