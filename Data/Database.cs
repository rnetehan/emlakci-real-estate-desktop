using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;

namespace emlakci.Data
{
    public static class Database
    {
        public static string DbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "emlak.db");

        public static SQLiteConnection GetConnection()
        {
            var conn = new SQLiteConnection($"Data Source={DbPath};Version=3;");
            conn.Open();
            return conn;
        }

        public static void Initialize()
        {
            if (!File.Exists(DbPath))
                SQLiteConnection.CreateFile(DbPath);

            using (var conn = GetConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS Users (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Username TEXT NOT NULL UNIQUE,
                    Password TEXT NOT NULL,
                    Role TEXT NOT NULL
                );
                CREATE TABLE IF NOT EXISTS Districts (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL UNIQUE
                );
                CREATE TABLE IF NOT EXISTS Neighborhoods (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    DistrictId INTEGER NOT NULL,
                    Name TEXT NOT NULL
                );
                CREATE TABLE IF NOT EXISTS Apartments (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Title TEXT NOT NULL,
                    Price REAL NOT NULL,
                    DistrictId INTEGER NOT NULL,
                    NeighborhoodId INTEGER NOT NULL,
                    NetM2 INTEGER,
                    GrossM2 INTEGER,
                    RoomCount TEXT,
                    Floor INTEGER,
                    Description TEXT,
                    AramaTipi TEXT DEFAULT 'Satılık',
                    EsyaliMi INTEGER DEFAULT 0,
                    TaksitliMi INTEGER DEFAULT 0
                );
                CREATE TABLE IF NOT EXISTS ApartmentImages (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    ApartmentId INTEGER NOT NULL,
                    ImagePath TEXT,
                    ImageData BLOB
                );
                ";
                cmd.ExecuteNonQuery();

                // --- Eski Veritabanları İçin Sütun Güncellemeleri ---
                var columns = new Dictionary<string, string>();
                try
                {
                    using (var checkCmd = conn.CreateCommand())
                    {
                        checkCmd.CommandText = "PRAGMA table_info(Apartments)";
                        using (var reader = checkCmd.ExecuteReader())
                        {
                            while (reader.Read())
                                columns[reader["name"].ToString()] = reader["type"].ToString();
                        }
                    }
                }
                catch { }

                // Eski kodlarda kalan yanlış sütun isimlerini temizle / yenilerini ekle
                if (!columns.ContainsKey("AramaTipi"))
                    using (var alter = conn.CreateCommand()) { alter.CommandText = "ALTER TABLE Apartments ADD COLUMN AramaTipi TEXT DEFAULT 'Satılık'"; alter.ExecuteNonQuery(); }

                if (!columns.ContainsKey("EsyaliMi"))
                    using (var alter = conn.CreateCommand()) { alter.CommandText = "ALTER TABLE Apartments ADD COLUMN EsyaliMi INTEGER DEFAULT 0"; alter.ExecuteNonQuery(); }

                if (!columns.ContainsKey("TaksitliMi"))
                    using (var alter = conn.CreateCommand()) { alter.CommandText = "ALTER TABLE Apartments ADD COLUMN TaksitliMi INTEGER DEFAULT 0"; alter.ExecuteNonQuery(); }

                // Yeni Özellikler (Asansör, Otopark vb.)
                if (!columns.ContainsKey("Asansorlu"))
                    using (var alter = conn.CreateCommand()) { alter.CommandText = "ALTER TABLE Apartments ADD COLUMN Asansorlu INTEGER DEFAULT 0"; alter.ExecuteNonQuery(); }

                if (!columns.ContainsKey("Otoparkli"))
                    using (var alter = conn.CreateCommand()) { alter.CommandText = "ALTER TABLE Apartments ADD COLUMN Otoparkli INTEGER DEFAULT 0"; alter.ExecuteNonQuery(); }

                if (!columns.ContainsKey("Balkonlu"))
                    using (var alter = conn.CreateCommand()) { alter.CommandText = "ALTER TABLE Apartments ADD COLUMN Balkonlu INTEGER DEFAULT 0"; alter.ExecuteNonQuery(); }

                if (!columns.ContainsKey("Depolu"))
                    using (var alter = conn.CreateCommand()) { alter.CommandText = "ALTER TABLE Apartments ADD COLUMN Depolu INTEGER DEFAULT 0"; alter.ExecuteNonQuery(); }

                if (!columns.ContainsKey("Bahceli"))
                    using (var alter = conn.CreateCommand()) { alter.CommandText = "ALTER TABLE Apartments ADD COLUMN Bahceli INTEGER DEFAULT 0"; alter.ExecuteNonQuery(); }

                if (!columns.ContainsKey("KrediyeUygun"))
                    using (var alter = conn.CreateCommand()) { alter.CommandText = "ALTER TABLE Apartments ADD COLUMN KrediyeUygun INTEGER DEFAULT 0"; alter.ExecuteNonQuery(); }

                // Resimler için ImageData kontrolü
                var imgColumns = new Dictionary<string, string>();
                try
                {
                    using (var checkCmd = conn.CreateCommand())
                    {
                        checkCmd.CommandText = "PRAGMA table_info(ApartmentImages)";
                        using (var reader = checkCmd.ExecuteReader())
                        {
                            while (reader.Read())
                                imgColumns[reader["name"].ToString()] = reader["type"].ToString();
                        }
                    }
                }
                catch { }

                if (!imgColumns.ContainsKey("ImageData"))
                    using (var alter = conn.CreateCommand()) { alter.CommandText = "ALTER TABLE ApartmentImages ADD COLUMN ImageData BLOB"; alter.ExecuteNonQuery(); }
            }

            SeedData.Run();
        }
    }
}