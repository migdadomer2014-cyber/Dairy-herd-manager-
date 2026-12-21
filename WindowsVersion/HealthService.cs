using Microsoft.Data.Sqlite;

namespace DairyHerdManager.Windows
{
    public class HealthRecord
    {
        public int Id { get; set; }
        public int CowId { get; set; }
        public string EarTag { get; set; } = "";
        public DateTime RecordDate { get; set; }
        public string Diagnosis { get; set; } = "";
        public string Treatment { get; set; } = "";
        public string Vaccine { get; set; } = "";
        public DateTime? NextVaccineDate { get; set; }
        public string Notes { get; set; } = "";
    }

    public static class HealthService
    {
        private static string ConnectionString =>
            $"Data Source={Database.GetDatabasePath()}";

        public static void AddHealthRecord(
            string earTag,
            DateTime recordDate,
            string diagnosis,
            string treatment,
            string vaccine,
            DateTime? nextVaccineDate,
            string notes = "")
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText = @"
                INSERT INTO HealthRecords
                (CowId, RecordDate, Diagnosis, Treatment, Vaccine, Notes)
                SELECT Id, @date, @diagnosis, @treatment, @vaccine, @notes
                FROM Cows
                WHERE EarTag = @tag;

                SELECT changes();
            ";

            command.Parameters.AddWithValue("@tag", earTag.Trim());
            command.Parameters.AddWithValue(
                "@date", recordDate.ToString("yyyy-MM-dd"));
            command.Parameters.AddWithValue("@diagnosis", diagnosis);
            command.Parameters.AddWithValue("@treatment", treatment);
            command.Parameters.AddWithValue("@vaccine", vaccine);
            command.Parameters.AddWithValue("@notes", notes);

            int inserted = Convert.ToInt32(command.ExecuteScalar());

            if (inserted == 0)
                throw new InvalidOperationException(
                    "لم يتم العثور على بقرة بهذا الرقم.");

            // حفظ موعد التحصين القادم في جدول منفصل.
            if (nextVaccineDate.HasValue && !string.IsNullOrWhiteSpace(vaccine))
            {
                using var vaccineCommand = connection.CreateCommand();

                vaccineCommand.CommandText = @"
                    INSERT INTO VaccinationReminders
                    (CowId, VaccineName, DueDate)
                    SELECT Id, @vaccine, @dueDate
                    FROM Cows
                    WHERE EarTag = @tag;
                ";

                vaccineCommand.Parameters.AddWithValue("@tag", earTag.Trim());
                vaccineCommand.Parameters.AddWithValue("@vaccine", vaccine);
                vaccineCommand.Parameters.AddWithValue(
                    "@dueDate", nextVaccineDate.Value.ToString("yyyy-MM-dd"));

                vaccineCommand.ExecuteNonQuery();
            }
        }

        public static List<HealthRecord> GetCowHealthHistory(string earTag)
        {
            var records = new List<HealthRecord>();

            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText = @"
                SELECT h.Id, h.CowId, c.EarTag, h.RecordDate,
                       h.Diagnosis, h.Treatment, h.Vaccine, h.Notes
                FROM HealthRecords h
                INNER JOIN Cows c ON c.Id = h.CowId
                WHERE c.EarTag = @tag
                ORDER BY h.RecordDate DESC;
            ";

            command.Parameters.AddWithValue("@tag", earTag.Trim());

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                records.Add(new HealthRecord
                {
                    Id = reader.GetInt32(0),
                    CowId = reader.GetInt32(1),
                    EarTag = reader.GetString(2),
                    RecordDate = DateTime.Parse(reader.GetString(3)),
                    Diagnosis = reader.IsDBNull(4) ? "" : reader.GetString(4),
                    Treatment = reader.IsDBNull(5) ? "" : reader.GetString(5),
                    Vaccine = reader.IsDBNull(6) ? "" : reader.GetString(6),
                    Notes = reader.IsDBNull(7) ? "" : reader.GetString(7)
                });
            }

            return records;
        }

        public static List<string> GetDueVaccinations()
        {
            var reminders = new List<string>();

            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText = @"
                SELECT c.EarTag, v.VaccineName, v.DueDate
                FROM VaccinationReminders v
                INNER JOIN Cows c ON c.Id = v.CowId
                WHERE v.DueDate <= @today
                ORDER BY v.DueDate;
            ";

            command.Parameters.AddWithValue(
                "@today", DateTime.Today.ToString("yyyy-MM-dd"));

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                reminders.Add(
                    $"البقرة {reader.GetString(0)} - " +
                    $"{reader.GetString(1)} - موعد التحصين {reader.GetString(2)}");
            }

            return reminders;
        }
    }
}
