using System.Collections.Generic;
using System.Data.SQLite;
using emlakci.Data;
using emlakci.Models;

namespace emlakci.Services
{
    public class DistrictService
    {
        public List<ComboItem> GetAll()
        {
            var list = new List<ComboItem>();
            using (var conn = Database.GetConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT Id, Name FROM Districts ORDER BY Name";
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        list.Add(new ComboItem { Id = r.GetInt32(0), Name = r.GetString(1) });
            }
            return list;
        }

        public List<ComboItem> GetNeighborhoods(int districtId)
        {
            var list = new List<ComboItem>();
            using (var conn = Database.GetConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT Id, Name FROM Neighborhoods WHERE DistrictId=@d ORDER BY Name";
                cmd.Parameters.AddWithValue("@d", districtId);
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        list.Add(new ComboItem { Id = r.GetInt32(0), Name = r.GetString(1) });
            }
            return list;
        }
    }
}