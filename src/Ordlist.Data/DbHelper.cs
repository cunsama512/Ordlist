using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace Ordlist.Data
{
    public class DbHelper
    {
        public string DatabasePath { get; }
        public string ConnectionString => $"Data Source={DatabasePath};Foreign Keys=True;";

        public DbHelper(string? databasePath = null)
        {
            if (string.IsNullOrWhiteSpace(databasePath))
            {
                string dataDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
                Directory.CreateDirectory(dataDir);
                DatabasePath = Path.Combine(dataDir, "ordlist.db");
            }
            else
            {
                string? dir = Path.GetDirectoryName(databasePath);
                if (!string.IsNullOrEmpty(dir))
                    Directory.CreateDirectory(dir);
                DatabasePath = databasePath;
            }
        }

        public SqliteConnection CreateConnection()
        {
            var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "PRAGMA foreign_keys = ON;";
            cmd.ExecuteNonQuery();
            return conn;
        }

        public void InitializeDatabase()
        {
            string sqlPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Migrations", "init_sqlite.sql");
            if (!File.Exists(sqlPath))
            {
                throw new FileNotFoundException($"Không tìm thấy script khởi tạo CSDL: {sqlPath}");
            }

            string sql = File.ReadAllText(sqlPath);
            using var conn = CreateConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            cmd.ExecuteNonQuery();
        }

        public string BackupDatabase(string backupDir)
        {
            Directory.CreateDirectory(backupDir);
            string fileName = $"ordlist_backup_{DateTime.Now:yyyy-MM-dd_HHmmss}.db";
            string targetPath = Path.Combine(backupDir, fileName);

            using var source = CreateConnection();
            using var dest = new SqliteConnection($"Data Source={targetPath}");
            dest.Open();
            source.BackupDatabase(dest);
            return targetPath;
        }
    }
}
