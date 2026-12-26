using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Drawing;
using System.IO;
using emlakci.Data;
using emlakci.Models;

namespace emlakci.Services
{
    public class ApartmentService
    {
        public ApartmentService() { }

        public int AddApartment(Apartment a, List<string> sourceImagePaths)
        {
            using (var conn = Database.GetConnection())
            using (var transaction = conn.BeginTransaction())
            {
                int newId;
                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = transaction;
                    cmd.CommandText = @"
                        INSERT INTO Apartments (Title, Price, DistrictId, NeighborhoodId, NetM2, GrossM2, RoomCount, Floor, Description, AramaTipi, EsyaliMi, TaksitliMi, Asansorlu, Otoparkli, Balkonlu, Depolu, Bahceli, KrediyeUygun)
                        VALUES (@t,@p,@d,@n,@net,@gross,@r,@f,@desc,@tip,@esyali,@taksitli,@asansor,@otopark,@balkon,@depo,@bahce,@kredi);
                        SELECT last_insert_rowid();";
                    cmd.Parameters.AddWithValue("@t", a.Title);
                    cmd.Parameters.AddWithValue("@p", a.Price);
                    cmd.Parameters.AddWithValue("@d", a.DistrictId);
                    cmd.Parameters.AddWithValue("@n", a.NeighborhoodId);
                    cmd.Parameters.AddWithValue("@net", a.NetM2);
                    cmd.Parameters.AddWithValue("@gross", a.GrossM2);
                    cmd.Parameters.AddWithValue("@r", a.RoomCount ?? "");
                    cmd.Parameters.AddWithValue("@f", a.Floor);
                    cmd.Parameters.AddWithValue("@desc", a.Description ?? "");
                    cmd.Parameters.AddWithValue("@tip", a.AramaTipi ?? "Satılık");

                    cmd.Parameters.AddWithValue("@esyali", a.EsyaliMi ? 1 : 0);
                    cmd.Parameters.AddWithValue("@taksitli", a.TaksitliMi ? 1 : 0);
                    cmd.Parameters.AddWithValue("@asansor", a.Asansorlu ? 1 : 0);
                    cmd.Parameters.AddWithValue("@otopark", a.Otoparkli ? 1 : 0);
                    cmd.Parameters.AddWithValue("@balkon", a.Balkonlu ? 1 : 0);
                    cmd.Parameters.AddWithValue("@depo", a.Depolu ? 1 : 0);
                    cmd.Parameters.AddWithValue("@bahce", a.Bahceli ? 1 : 0);
                    cmd.Parameters.AddWithValue("@kredi", a.KrediyeUygun ? 1 : 0);

                    newId = Convert.ToInt32(cmd.ExecuteScalar());
                }

                InsertImages(conn, transaction, newId, sourceImagePaths);
                transaction.Commit();
                return newId;
            }
        }

        public void UpdateApartment(Apartment a, List<string> sourceImagePaths = null, List<int> imageIdsToDelete = null)
        {
            using (var conn = Database.GetConnection())
            using (var transaction = conn.BeginTransaction())
            using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = transaction;
                cmd.CommandText = @"
                    UPDATE Apartments SET 
                        Title=@t, Price=@p, DistrictId=@d, NeighborhoodId=@n,
                        NetM2=@net, GrossM2=@gross, RoomCount=@r, Floor=@f, Description=@desc,
                        AramaTipi=@tip, EsyaliMi=@esyali, TaksitliMi=@taksitli, 
                        Asansorlu=@asansor, Otoparkli=@otopark, Balkonlu=@balkon, 
                        Depolu=@depo, Bahceli=@bahce, KrediyeUygun=@kredi
                    WHERE Id=@id";
                cmd.Parameters.AddWithValue("@t", a.Title);
                cmd.Parameters.AddWithValue("@p", a.Price);
                cmd.Parameters.AddWithValue("@d", a.DistrictId);
                cmd.Parameters.AddWithValue("@n", a.NeighborhoodId);
                cmd.Parameters.AddWithValue("@net", a.NetM2);
                cmd.Parameters.AddWithValue("@gross", a.GrossM2);
                cmd.Parameters.AddWithValue("@r", a.RoomCount ?? "");
                cmd.Parameters.AddWithValue("@f", a.Floor);
                cmd.Parameters.AddWithValue("@desc", a.Description ?? "");
                cmd.Parameters.AddWithValue("@tip", a.AramaTipi ?? "Satılık");

                cmd.Parameters.AddWithValue("@esyali", a.EsyaliMi ? 1 : 0);
                cmd.Parameters.AddWithValue("@taksitli", a.TaksitliMi ? 1 : 0);
                cmd.Parameters.AddWithValue("@asansor", a.Asansorlu ? 1 : 0);
                cmd.Parameters.AddWithValue("@otopark", a.Otoparkli ? 1 : 0);
                cmd.Parameters.AddWithValue("@balkon", a.Balkonlu ? 1 : 0);
                cmd.Parameters.AddWithValue("@depo", a.Depolu ? 1 : 0);
                cmd.Parameters.AddWithValue("@bahce", a.Bahceli ? 1 : 0);
                cmd.Parameters.AddWithValue("@kredi", a.KrediyeUygun ? 1 : 0);

                cmd.Parameters.AddWithValue("@id", a.Id);
                if (cmd.ExecuteNonQuery() != 1)
                    throw new InvalidOperationException("Daire kaydı bulunamadı; değişiklikler kaydedilmedi.");

                if (imageIdsToDelete != null)
                {
                    foreach (var imageId in imageIdsToDelete)
                    {
                        using (var delete = conn.CreateCommand())
                        {
                            delete.Transaction = transaction;
                            delete.CommandText = "DELETE FROM ApartmentImages WHERE Id=@imageId AND ApartmentId=@apartmentId";
                            delete.Parameters.AddWithValue("@imageId", imageId);
                            delete.Parameters.AddWithValue("@apartmentId", a.Id);
                            delete.ExecuteNonQuery();
                        }
                    }
                }

                InsertImages(conn, transaction, a.Id, sourceImagePaths);
                transaction.Commit();
            }
        }

        public void AddImagesToApartment(int apartmentId, List<string> sourcePaths)
        {
            using (var conn = Database.GetConnection())
            using (var transaction = conn.BeginTransaction())
            {
                InsertImages(conn, transaction, apartmentId, sourcePaths);
                transaction.Commit();
            }
        }

        private static void InsertImages(SQLiteConnection conn, SQLiteTransaction transaction, int apartmentId, List<string> sourcePaths)
        {
            if (sourcePaths == null) return;

            foreach (var src in sourcePaths)
            {
                byte[] imgData = File.ReadAllBytes(src);
                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = transaction;
                    cmd.CommandText = "INSERT INTO ApartmentImages (ApartmentId, ImagePath, ImageData) VALUES (@a,@p,@data)";
                    cmd.Parameters.AddWithValue("@a", apartmentId);
                    cmd.Parameters.AddWithValue("@p", src);
                    cmd.Parameters.AddWithValue("@data", imgData);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteImagesById(List<int> imageIds)
        {
            if (imageIds == null || imageIds.Count == 0) return;
            using (var conn = Database.GetConnection())
            {
                foreach (var id in imageIds)
                {
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "DELETE FROM ApartmentImages WHERE Id=@id";
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }

        public List<Apartment> GetAll(
     int? districtId = null,
     int? neighborhoodId = null,
     decimal? minPrice = null,
     decimal? maxPrice = null,
     int? minM2 = null,
     int? maxM2 = null,
     string roomCount = null,
     string aramaMetni = null,
     string aramaTipi = null,
     bool? esyaliMi = null,
     bool? taksitliMi = null,
     bool? asansorlu = null,
     bool? otoparkli = null,
     bool? balkonlu = null,
     bool? depolu = null,
     bool? bahceli = null,
     bool? krediyeUygun = null,
     string siralama = null,
     int? apartmentId = null,
     bool loadAllImages = false)
        {
            var list = new List<Apartment>();
            using (var conn = Database.GetConnection())
            using (var cmd = conn.CreateCommand())
            {
                var sql = @"SELECT a.*, d.Name AS DistrictName, n.Name AS NeighborhoodName
                            FROM Apartments a
                            JOIN Districts d ON d.Id = a.DistrictId
                            JOIN Neighborhoods n ON n.Id = a.NeighborhoodId
                            WHERE 1=1";

                if (apartmentId.HasValue) { sql += " AND a.Id=@id"; cmd.Parameters.AddWithValue("@id", apartmentId.Value); }
                if (districtId.HasValue) { sql += " AND a.DistrictId=@d"; cmd.Parameters.AddWithValue("@d", districtId); }
                if (neighborhoodId.HasValue) { sql += " AND a.NeighborhoodId=@n"; cmd.Parameters.AddWithValue("@n", neighborhoodId); }
                if (minPrice.HasValue) { sql += " AND a.Price>=@min"; cmd.Parameters.AddWithValue("@min", minPrice); }
                if (maxPrice.HasValue) { sql += " AND a.Price<=@max"; cmd.Parameters.AddWithValue("@max", maxPrice); }
                if (minM2.HasValue) { sql += " AND a.NetM2>=@minM2"; cmd.Parameters.AddWithValue("@minM2", minM2); }
                if (maxM2.HasValue) { sql += " AND a.NetM2<=@maxM2"; cmd.Parameters.AddWithValue("@maxM2", maxM2); }
                if (!string.IsNullOrEmpty(roomCount)) { sql += " AND a.RoomCount=@room"; cmd.Parameters.AddWithValue("@room", roomCount); }

                if (!string.IsNullOrWhiteSpace(aramaMetni)) { sql += " AND a.Title LIKE @arama"; cmd.Parameters.AddWithValue("@arama", "%" + aramaMetni.Trim() + "%"); }
                if (!string.IsNullOrWhiteSpace(aramaTipi)) { sql += " AND a.AramaTipi=@tip"; cmd.Parameters.AddWithValue("@tip", aramaTipi); }

                if (esyaliMi.HasValue) { sql += " AND a.EsyaliMi=@esyali"; cmd.Parameters.AddWithValue("@esyali", esyaliMi.Value ? 1 : 0); }
                if (taksitliMi.HasValue) { sql += " AND a.TaksitliMi=@taksitli"; cmd.Parameters.AddWithValue("@taksitli", taksitliMi.Value ? 1 : 0); }
                if (asansorlu.HasValue) { sql += " AND a.Asansorlu=@asansor"; cmd.Parameters.AddWithValue("@asansor", asansorlu.Value ? 1 : 0); }
                if (otoparkli.HasValue) { sql += " AND a.Otoparkli=@otopark"; cmd.Parameters.AddWithValue("@otopark", otoparkli.Value ? 1 : 0); }
                if (balkonlu.HasValue) { sql += " AND a.Balkonlu=@balkon"; cmd.Parameters.AddWithValue("@balkon", balkonlu.Value ? 1 : 0); }
                if (depolu.HasValue) { sql += " AND a.Depolu=@depo"; cmd.Parameters.AddWithValue("@depo", depolu.Value ? 1 : 0); }
                if (bahceli.HasValue) { sql += " AND a.Bahceli=@bahce"; cmd.Parameters.AddWithValue("@bahce", bahceli.Value ? 1 : 0); }
                if (krediyeUygun.HasValue) { sql += " AND a.KrediyeUygun=@kredi"; cmd.Parameters.AddWithValue("@kredi", krediyeUygun.Value ? 1 : 0); }

                // Sıralama
                if (siralama == "Fiyat Artan") sql += " ORDER BY a.Price ASC";
                else if (siralama == "Fiyat Azalan") sql += " ORDER BY a.Price DESC";
                else sql += " ORDER BY a.Id DESC";

                cmd.CommandText = sql;
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        var a = new Apartment
                        {
                            Id = r.GetInt32(r.GetOrdinal("Id")),
                            Title = r["Title"].ToString(),
                            Price = Convert.ToDecimal(r["Price"]),
                            DistrictId = Convert.ToInt32(r["DistrictId"]),
                            NeighborhoodId = Convert.ToInt32(r["NeighborhoodId"]),
                            NetM2 = r["NetM2"] == DBNull.Value ? 0 : Convert.ToInt32(r["NetM2"]),
                            GrossM2 = r["GrossM2"] == DBNull.Value ? 0 : Convert.ToInt32(r["GrossM2"]),
                            RoomCount = r["RoomCount"].ToString(),
                            Floor = r["Floor"] == DBNull.Value ? 0 : Convert.ToInt32(r["Floor"]),
                            Description = r["Description"].ToString(),
                            DistrictName = r["DistrictName"].ToString(),
                            NeighborhoodName = r["NeighborhoodName"].ToString(),
                            AramaTipi = r["AramaTipi"] != DBNull.Value ? r["AramaTipi"].ToString() : "Satılık",

                            EsyaliMi = r["EsyaliMi"] != DBNull.Value && Convert.ToInt32(r["EsyaliMi"]) == 1,
                            TaksitliMi = r["TaksitliMi"] != DBNull.Value && Convert.ToInt32(r["TaksitliMi"]) == 1,
                            Asansorlu = r["Asansorlu"] != DBNull.Value && Convert.ToInt32(r["Asansorlu"]) == 1,
                            Otoparkli = r["Otoparkli"] != DBNull.Value && Convert.ToInt32(r["Otoparkli"]) == 1,
                            Balkonlu = r["Balkonlu"] != DBNull.Value && Convert.ToInt32(r["Balkonlu"]) == 1,
                            Depolu = r["Depolu"] != DBNull.Value && Convert.ToInt32(r["Depolu"]) == 1,
                            Bahceli = r["Bahceli"] != DBNull.Value && Convert.ToInt32(r["Bahceli"]) == 1,
                            KrediyeUygun = r["KrediyeUygun"] != DBNull.Value && Convert.ToInt32(r["KrediyeUygun"]) == 1
                        };
                        list.Add(a);
                    }
                }
            }

            foreach (var a in list) LoadImages(a, loadAllImages ? (int?)null : 1);
            return list;
        }

        public Apartment GetById(int id)
        {
            var apartments = GetAll(apartmentId: id, loadAllImages: true);
            return apartments.Count == 0 ? null : apartments[0];
        }

        public void LoadImages(Apartment a, int? maxImages = null)
        {
            foreach (var image in a.Images)
                image.Dispose();
            a.Images.Clear();
            a.ImageIds.Clear();
            using (var conn = Database.GetConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT Id, ImageData FROM ApartmentImages WHERE ApartmentId=@id AND ImageData IS NOT NULL ORDER BY Id";
                if (maxImages.HasValue)
                {
                    cmd.CommandText += " LIMIT @limit";
                    cmd.Parameters.AddWithValue("@limit", maxImages.Value);
                }
                cmd.Parameters.AddWithValue("@id", a.Id);
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        int imgId = r.GetInt32(0);
                        if (r["ImageData"] != DBNull.Value)
                        {
                            byte[] data = (byte[])r["ImageData"];
                            using (var ms = new MemoryStream(data))
                            using (var temp = Image.FromStream(ms))
                            {
                                a.Images.Add(maxImages.HasValue ? CreateThumbnail(temp, 360, 240) : new Bitmap(temp));
                                a.ImageIds.Add(imgId);
                            }
                        }
                    }
                }
            }
        }

        private static Bitmap CreateThumbnail(Image image, int maxWidth, int maxHeight)
        {
            double scale = Math.Min(1.0, Math.Min((double)maxWidth / image.Width, (double)maxHeight / image.Height));
            int width = Math.Max(1, (int)Math.Round(image.Width * scale));
            int height = Math.Max(1, (int)Math.Round(image.Height * scale));
            var thumbnail = new Bitmap(width, height);
            using (var graphics = Graphics.FromImage(thumbnail))
            {
                graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                graphics.DrawImage(image, 0, 0, width, height);
            }
            return thumbnail;
        }

        public void DeleteApartment(int id)
        {
            using (var conn = Database.GetConnection())
            using (var transaction = conn.BeginTransaction())
            using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = transaction;
                cmd.CommandText = "DELETE FROM ApartmentImages WHERE ApartmentId=@id; DELETE FROM Apartments WHERE Id=@id;";
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
                transaction.Commit();
            }
        }
    }
}