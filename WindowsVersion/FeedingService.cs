using Microsoft.Data.Sqlite;

namespace DairyHerdManager.Windows
{
    public class FeedingRecord
    {
        public int Id { get; set; }
        public string GroupName { get; set; } = "";
        public string FeedName { get; set; } = "";
        public DateTime RecordDate { get; set; }
        public double QuantityKg { get; set; }
        public string Notes { get; set; } = "";
    }

    public static class FeedingService
    {
        private static string ConnectionString =>
            $"Data Source={Database.GetDatabasePath()}";

        public static void AddFeedRecord(
            string groupName,
            string feedName,
            DateTime date,
            double quantityKg,
            string notes = "")
        {
            if (quantityKg <= 0)
                throw new ArgumentException("يجب أن تكون كمية العلف أكبر من صفر.");

            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText = @"
                INSERT INTO FeedingRecords
                (GroupName, FeedName, RecordDate, QuantityKg, Notes)
                VALUES
                (@group, @feed, @date, @quantity, @notes);
            ";

            command.Parameters.AddWithValue("@group", groupName);
            command.Parameters.AddWithValue("@feed", feedName);
            command.Parameters.AddWithValue(
                "@date", date.ToString("yyyy-MM-dd"));
            command.Parameters.AddWithValue("@quantity", quantityKg);
            command.Parameters.AddWithValue("@notes", notes);

            command.ExecuteNonQuery();
        }

        public static double GetDailyFeedTotal(DateTime date)
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText = @"
                SELECT COALESCE(SUM(QuantityKg), 0)
                FROM FeedingRecords
                WHERE RecordDate = @date;
            ";

            command.Parameters.AddWithValue(
                "@date", date.ToString("yyyy-MM-dd"));

            return Convert.ToDouble(command.ExecuteScalar());
        }

        public static List<FeedingRecord> GetDailyFeedRecords(DateTime date)
        {
            var records = new List<FeedingRecord>();

            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText = @"
                SELECT Id, GroupName, FeedName,
                       RecordDate, QuantityKg, Notes
                FROM FeedingRecords
                WHERE RecordDate = @date
                ORDER BY GroupName, FeedName;
            ";

            command.Parameters.AddWithValue(
                "@date", date.ToString("yyyy-MM-dd"));

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                records.Add(new FeedingRecord
                {
                    Id = reader.GetInt32(0),
                    GroupName = reader.GetString(1),
                    FeedName = reader.GetString(2),
                    RecordDate = DateTime.Parse(reader.GetString(3)),
                    QuantityKg = reader.GetDouble(4),
                    Notes = reader.IsDBNull(5) ? "" : reader.GetString(5)
                });
            }

            return records;
        }
    }
}
