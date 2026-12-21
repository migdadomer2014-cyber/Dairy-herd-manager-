using Microsoft.Data.Sqlite;

namespace DairyHerdManager.Windows
{
    public class BreedingRecord
    {
        public int Id { get; set; }
        public int CowId { get; set; }
        public string EarTag { get; set; } = "";
        public DateTime InseminationDate { get; set; }
        public string BullName { get; set; } = "";
        public DateTime FirstPregnancyCheck =>
            InseminationDate.AddDays(45);
        public DateTime ExpectedCalvingDate =>
            InseminationDate.AddDays(283);
        public DateTime DryOffDate =>
            ExpectedCalvingDate.AddDays(-60);
        public string PregnancyStatus { get; set; } = "غير مفحوص";
    }

    public static class BreedingService
    {
        private static string ConnectionString =>
            $"Data Source={Database.GetDatabasePath()}";

        public static void AddInsemination(
            string earTag,
            DateTime inseminationDate,
            string bullName = "")
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText = @"
                INSERT INTO BreedingRecords
                (CowId, InseminationDate, BullName,
                 PregnancyCheckDate, PregnancyStatus,
                 ExpectedCalvingDate)
                SELECT Id, @date, @bull,
                       @checkDate, 'غير مفحوص', @calvingDate
                FROM Cows
                WHERE EarTag = @tag;

                SELECT changes();
            ";

            command.Parameters.AddWithValue("@tag", earTag.Trim());
            command.Parameters.AddWithValue(
                "@date", inseminationDate.ToString("yyyy-MM-dd"));
            command.Parameters.AddWithValue("@bull", bullName);
            command.Parameters.AddWithValue(
                "@checkDate", inseminationDate.AddDays(45).ToString("yyyy-MM-dd"));
            command.Parameters.AddWithValue(
                "@calvingDate", inseminationDate.AddDays(283).ToString("yyyy-MM-dd"));

            int inserted = Convert.ToInt32(command.ExecuteScalar());

            if (inserted == 0)
                throw new InvalidOperationException(
                    "لم يتم العثور على بقرة بهذا الرقم.");
        }

        public static void UpdatePregnancyStatus(
            int recordId,
            string status,
            DateTime? checkDate = null)
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText = @"
                UPDATE BreedingRecords
                SET PregnancyStatus = @status,
                    PregnancyCheckDate = @checkDate
                WHERE Id = @id;
            ";

            command.Parameters.AddWithValue("@status", status);
            command.Parameters.AddWithValue(
                "@checkDate",
                checkDate?.ToString("yyyy-MM-dd") ?? DBNull.Value);
            command.Parameters.AddWithValue("@id", recordId);

            command.ExecuteNonQuery();
        }

        public static List<BreedingRecord> GetAllRecords()
        {
            var records = new List<BreedingRecord>();

            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText = @"
                SELECT b.Id, b.CowId, c.EarTag,
                       b.InseminationDate, b.BullName,
                       b.PregnancyStatus
                FROM BreedingRecords b
                INNER JOIN Cows c ON c.Id = b.CowId
                ORDER BY b.InseminationDate DESC;
            ";

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                records.Add(new BreedingRecord
                {
                    Id = reader.GetInt32(0),
                    CowId = reader.GetInt32(1),
                    EarTag = reader.GetString(2),
                    InseminationDate = DateTime.Parse(reader.GetString(3)),
                    BullName = reader.IsDBNull(4) ? "" : reader.GetString(4),
                    PregnancyStatus = reader.GetString(5)
                });
            }

            return records;
        }
    }
}
