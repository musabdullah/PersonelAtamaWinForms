using System;
using System.Data;
using System.Data.SQLite;
using System.IO;

namespace PersonelAtamaUygulamasi
{
    public static class DatabaseHelper
    {
        private static readonly string dbPath = Path.Combine(AppContext.BaseDirectory, "veritabani.db");
        private static readonly string connectionString = $"Data Source={dbPath};Version=3;";

        public static string DbPath => dbPath;

        private static SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(connectionString);
        }

        public static void ExecuteNonQuery(string query, params SQLiteParameter[] parameters)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                using (var command = new SQLiteCommand(query, connection))
                {
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }
                    command.ExecuteNonQuery();
                }
            }
        }

        public static DataTable ExecuteQuery(string query, params SQLiteParameter[] parameters)
        {
            DataTable dt = new DataTable();
            using (var connection = GetConnection())
            {
                using (var adapter = new SQLiteDataAdapter(query, connection))
                {
                    if (parameters != null)
                    {
                        adapter.SelectCommand.Parameters.AddRange(parameters);
                    }
                    adapter.Fill(dt);
                }
            }
            return dt;
        }

        public static object ExecuteScalar(string query, params SQLiteParameter[] parameters)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                using (var command = new SQLiteCommand(query, connection))
                {
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }
                    return command.ExecuteScalar();
                }
            }
        }

        public static void UpdateAtama(int atamaId, int yeniPersonelId)
        {
            string query = "UPDATE Atamalar SET PersonelId = @personelId WHERE Id = @atamaId;";
            ExecuteNonQuery(query,
                new SQLiteParameter("@personelId", yeniPersonelId),
                new SQLiteParameter("@atamaId", atamaId));
        }

        public static bool NoktaTarihKombinasyonuVarMi(int noktaId, string tarih, int? atamaIdToExclude = null)
        {
            string query = "SELECT COUNT(1) FROM Atamalar WHERE UygulamaNoktasiId = @noktaId AND Tarih = @tarih";
            var parameters = new System.Collections.Generic.List<SQLiteParameter>
            {
                new SQLiteParameter("@noktaId", noktaId),
                new SQLiteParameter("@tarih", tarih)
            };

            if (atamaIdToExclude.HasValue)
            {
                query += " AND Id != @atamaId";
                parameters.Add(new SQLiteParameter("@atamaId", atamaIdToExclude.Value));
            }

            long count = (long)ExecuteScalar(query, parameters.ToArray());
            return count > 0;
        }

        public static void DeleteAtama(int atamaId)
        {
            string query = "DELETE FROM Atamalar WHERE Id = @atamaId;";
            ExecuteNonQuery(query, new SQLiteParameter("@atamaId", atamaId));
        }
    }
}
