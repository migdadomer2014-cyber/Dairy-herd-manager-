using Microsoft.Data.Sqlite;

namespace DairyHerdManager.Windows
{
    public class MilkRecord
    {
        public int Id { get; set; }
        public int CowId { get; set; }
        public string EarTag { get; set; } = "";
        public string RecordDate { get; set; } = "";
        public double MorningMilk { get; set; }
        public double EveningMilk { get; set; }

        public double TotalMilk => MorningMilk + EveningMilk;
    }

    public static class MilkService
    {
        private static string ConnectionString =>
            $"Data Source={Database.GetDatabasePath()}";

        public static void AddMilkRecord(
            string earTag,
            DateTime date,
            double morningMilk,
            double eveningMilk)
        {
            if (morningMilk < 0 || eveningMilk < 0)
                throw new ArgumentException("كمية الحليب لا يمكن أن تكون سالبة.");

            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText = @"
                INSERT INTO MilkRecords
                (CowId, RecordDate, MorningMilk, EveningMilk)
                SELECT Id, @date, @morning, @evening
                FROM Cows
                WHERE EarTag = @tag;

                SELECT changes();
            ";

            command.Parameters.AddWithValue(
                "@tag", earTag.Trim());

            command.Parameters.AddWithValue(
                "@date", date.ToString("yyyy-MM-dd"));

            command.Parameters.AddWithValue(
                "@morning", morningMilk);

            command.Parameters.AddWithValue(
                "@evening", eveningMilk);

            int inserted = Convert.ToInt32(command.ExecuteScalar());

            if (inserted == 0)
                throw new InvalidOperationException(
                    "لم يتم العثور على بقرة بهذا الرقم.");
        }

        public static double GetDailyTotal(DateTime date)
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText = @"
                SELECT COALESCE(SUM(MorningMilk + EveningMilk), 0)
                FROM MilkRecords
                WHERE RecordDate = @date;
            ";

            command.Parameters.AddWithValue(
                "@date", date.ToString("yyyy-MM-dd"));

            return Convert.ToDouble(command.ExecuteScalar());
        }

        public static List<MilkRecord> GetDailyRecords(DateTime date)
        {
            var records = new List<MilkRecord>();

            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText = @"
                SELECT m.Id, m.CowId, c.EarTag,
                       m.RecordDate, m.MorningMilk, m.EveningMilk
                FROM MilkRecords m
                INNER JOIN Cows c ON c.Id = m.CowId
                WHERE m.RecordDate = @date
                ORDER BY c.EarTag;
            ";

            command.Parameters.AddWithValue(
                "@date", date.ToString("yyyy-MM-dd"));

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                records.Add(new MilkRecord
                {
                    Id = reader.GetInt32(0),
                    CowId = reader.GetInt32(1),
                    EarTag = reader.GetString(2),
                    RecordDate = reader.GetString(3),
                    MorningMilk = reader.GetDouble(4),
                    EveningMilk = reader.GetDouble(5)
                });
            }

            return records;
        }
    }
}
