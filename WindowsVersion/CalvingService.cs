using Microsoft.Data.Sqlite;

namespace DairyHerdManager.Windows
{
    public class CalvingRecord
    {
        public int Id { get; set; }
        public int CowId { get; set; }
        public string MotherTag { get; set; } = "";
        public DateTime CalvingDate { get; set; }
        public string CalfTag { get; set; } = "";
        public string CalfSex { get; set; } = "";
        public string Notes { get; set; } = "";
    }

    public static class CalvingService
    {
        private static string ConnectionString =>
            $"Data Source={Database.GetDatabasePath()}";

        public static void AddCalving(
            string motherTag,
            DateTime calvingDate,
            string calfTag,
            string calfSex,
            string notes = "")
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            using var transaction = connection.BeginTransaction();

            using var command = connection.CreateCommand();
            command.Transaction = transaction;

            command.CommandText = @"
                INSERT INTO CalvingRecords
                (CowId, CalvingDate, CalfTag, CalfSex, Notes)
                SELECT Id, @date, @calfTag, @sex, @notes
                FROM Cows
                WHERE EarTag = @motherTag;

                SELECT changes();
            ";

            command.Parameters.AddWithValue("@motherTag", motherTag.Trim());
            command.Parameters.AddWithValue(
                "@date", calvingDate.ToString("yyyy-MM-dd"));
            command.Parameters.AddWithValue("@calfTag", calfTag.Trim());
            command.Parameters.AddWithValue("@sex", calfSex);
            command.Parameters.AddWithValue("@notes", notes);

            int inserted = Convert.ToInt32(command.ExecuteScalar());

            if (inserted == 0)
                throw new InvalidOperationException(
                    "لم يتم العثور على الأم بهذا الرقم.");

            transaction.Commit();
        }

        public static List<CalvingRecord> GetAllCalvings()
        {
            var records = new List<CalvingRecord>();

            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText = @"
                SELECT r.Id, r.CowId, c.EarTag,
                       r.CalvingDate, r.CalfTag,
                       r.CalfSex, r.Notes
                FROM CalvingRecords r
                INNER JOIN Cows c ON c.Id = r.CowId
                ORDER BY r.CalvingDate DESC;
            ";

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                records.Add(new CalvingRecord
                {
                    Id = reader.GetInt32(0),
                    CowId = reader.GetInt32(1),
                    MotherTag = reader.GetString(2),
                    CalvingDate = DateTime.Parse(reader.GetString(3)),
                    CalfTag = reader.IsDBNull(4) ? "" : reader.GetString(4),
                    CalfSex = reader.IsDBNull(5) ? "" : reader.GetString(5),
                    Notes = reader.IsDBNull(6) ? "" : reader.GetString(6)
                });
            }

            return records;
        }

        public static int CountCalvingsThisYear()
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText = @"
                SELECT COUNT(*)
                FROM CalvingRecords
                WHERE substr(CalvingDate, 1, 4) = @year;
            ";

            command.Parameters.AddWithValue(
                "@year", DateTime.Today.Year.ToString());

            return Convert.ToInt32(command.ExecuteScalar());
        }
    }
}
