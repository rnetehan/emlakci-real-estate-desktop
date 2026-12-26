using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.IO;
using emlakci.Data;

namespace emlakci.Services
{
    public class DatabaseBackupService
    {
        private static readonly Dictionary<string, string[]> RequiredColumns = new Dictionary<string, string[]>
        {
            { "Users", new[] { "Id", "Username", "Password", "Role" } },
            { "Districts", new[] { "Id", "Name" } },
            { "Neighborhoods", new[] { "Id", "DistrictId", "Name" } },
            {
                "Apartments",
                new[]
                {
                    "Id", "Title", "Price", "DistrictId", "NeighborhoodId", "NetM2", "GrossM2",
                    "RoomCount", "Floor", "Description", "AramaTipi", "EsyaliMi", "TaksitliMi",
                    "Asansorlu", "Otoparkli", "Balkonlu", "Depolu", "Bahceli", "KrediyeUygun"
                }
            },
            { "ApartmentImages", new[] { "Id", "ApartmentId", "ImagePath", "ImageData" } }
        };

        public void CreateBackup(string destinationPath)
        {
            string destination = GetFullPath(destinationPath, "Yedek dosyası yolu");
            string databasePath = Path.GetFullPath(Database.DbPath);
            EnsureDifferentFile(destination, databasePath);
            EnsureDirectoryExists(destination);

            string temporaryPath = GetTemporaryPath(destination);
            try
            {
                using (var source = Database.GetConnection())
                    CopyDatabase(source, temporaryPath);

                ValidateDatabase(temporaryPath);

                if (File.Exists(destination))
                    File.Replace(temporaryPath, destination, null);
                else
                    File.Move(temporaryPath, destination);
            }
            finally
            {
                if (File.Exists(temporaryPath))
                    File.Delete(temporaryPath);
            }
        }

        public void RestoreBackup(string backupPath)
        {
            string sourcePath = GetFullPath(backupPath, "Yedek dosyası yolu");
            string databasePath = Path.GetFullPath(Database.DbPath);
            EnsureDifferentFile(sourcePath, databasePath);

            if (!File.Exists(sourcePath))
                throw new FileNotFoundException("Seçilen yedek dosyası bulunamadı.", sourcePath);

            ValidateDatabase(sourcePath);

            EnsureDirectoryExists(databasePath);
            string temporaryPath = GetTemporaryPath(databasePath);
            try
            {
                using (var source = OpenConnection(sourcePath, true))
                    CopyDatabase(source, temporaryPath);

                ValidateDatabase(temporaryPath);

                if (File.Exists(databasePath))
                    File.Replace(temporaryPath, databasePath, null);
                else
                    File.Move(temporaryPath, databasePath);
            }
            finally
            {
                if (File.Exists(temporaryPath))
                    File.Delete(temporaryPath);
            }
        }

        private static void CopyDatabase(SQLiteConnection source, string destinationPath)
        {
            if (source.State != ConnectionState.Open)
                source.Open();

            using (var destination = OpenConnection(destinationPath, false))
            {
                destination.Open();
                source.BackupDatabase(destination, "main", "main", -1, null, 0);
            }
        }

        private static SQLiteConnection OpenConnection(string path, bool readOnly)
        {
            var builder = new SQLiteConnectionStringBuilder
            {
                DataSource = path,
                Version = 3,
                ReadOnly = readOnly
            };
            return new SQLiteConnection(builder.ConnectionString);
        }

        private static void ValidateDatabase(string path)
        {
            if (!File.Exists(path) || new FileInfo(path).Length == 0)
                throw new InvalidDataException("Dosya boş veya geçerli bir SQLite veritabanı değil.");

            using (var connection = OpenConnection(path, true))
            {
                connection.Open();

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "PRAGMA integrity_check";
                    using (var reader = command.ExecuteReader())
                    {
                        bool hasResult = false;
                        while (reader.Read())
                        {
                            hasResult = true;
                            if (!string.Equals(reader.GetString(0), "ok", StringComparison.OrdinalIgnoreCase))
                                throw new InvalidDataException("Veritabanı bütünlük denetiminden geçemedi.");
                        }

                        if (!hasResult)
                            throw new InvalidDataException("Veritabanı bütünlük denetimi sonuç döndürmedi.");
                    }
                }

                foreach (var table in RequiredColumns)
                {
                    var actualColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = "PRAGMA table_info(" + table.Key + ")";
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                                actualColumns.Add(reader.GetString(1));
                        }
                    }

                    if (actualColumns.Count == 0)
                        throw new InvalidDataException("Yedek, uygulamanın gerekli tablolarını içermiyor: " + table.Key);

                    foreach (var column in table.Value)
                    {
                        if (!actualColumns.Contains(column))
                            throw new InvalidDataException("Yedekte gerekli sütun eksik: " + table.Key + "." + column);
                    }
                }
            }
        }

        private static string GetFullPath(string path, string description)
        {
            if (string.IsNullOrWhiteSpace(path))
                throw new ArgumentException(description + " belirtilmelidir.", "path");

            return Path.GetFullPath(path);
        }

        private static void EnsureDifferentFile(string firstPath, string secondPath)
        {
            if (string.Equals(firstPath, secondPath, StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Canlı veritabanı dosyası yedek olarak kullanılamaz.");
        }

        private static void EnsureDirectoryExists(string filePath)
        {
            string directory = Path.GetDirectoryName(filePath);
            if (string.IsNullOrEmpty(directory) || !Directory.Exists(directory))
                throw new DirectoryNotFoundException("Yedek klasörü bulunamadı.");
        }

        private static string GetTemporaryPath(string targetPath)
        {
            string directory = Path.GetDirectoryName(targetPath);
            string fileName = Path.GetFileName(targetPath);
            return Path.Combine(directory, fileName + "." + Guid.NewGuid().ToString("N") + ".tmp");
        }
    }
}
