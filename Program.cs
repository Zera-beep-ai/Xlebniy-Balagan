using Microsoft.Data.Sqlite;
using System;
using System.IO;
using System.Windows.Forms;

namespace Xlebniy_Balagan
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            Database.Initialize();

            Application.Run(new Form1());
        }
    }

    public static class Database
    {
        private static readonly string AppFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "XlebniyBalagan");

        private static readonly string DbPath = Path.Combine(AppFolder, "Xlebnaya_BD.db");

        public static string ConnectionString => $"Data Source={DbPath}";

        public static void Initialize()
        {
            if (!Directory.Exists(AppFolder))
            {
                Directory.CreateDirectory(AppFolder);
            }

            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            string sqlFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Xlebnaya_BD.sql");

            if (File.Exists(sqlFilePath))
            {
                string sqlScript = File.ReadAllText(sqlFilePath);
                using var command = connection.CreateCommand();
                command.CommandText = sqlScript;
                command.ExecuteNonQuery();
            }
        }
    }
}
