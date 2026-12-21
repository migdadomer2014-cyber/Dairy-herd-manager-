using Microsoft.Data.Sqlite;
using System.Collections.Generic;

namespace DairyHerdManager.Windows
{
    public class Cow
    {
        public int Id { get; set; }
        public string EarTag { get; set; } = "";
        public string Name { get; set; } = "";
        public string GroupName { get; set; } = "";
        public string BirthDate { get; set; } = "";
        public string Breed { get; set; } = "";
        public string Notes { get; set; } = "";
    }

    public static class CowService
    {
        private static string ConnectionString =>
            $"Data Source={Database.GetDatabasePath()}";

        public static void AddCow(Cow cow)
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText = @"
                INSERT INTO Cows
                (EarTag, Name, GroupName, BirthDate, Breed, Notes)
                VALUES
                (@tag, @name, @group, @birth, @breed, @notes);
            ";

            command.Parameters.AddWithValue("@tag", cow.EarTag);
            command.Parameters.AddWithValue("@name", cow.Name);
            command.Parameters.AddWithValue("@group", cow.GroupName);
            command.Parameters.AddWithValue("@birth", cow.BirthDate);
            command.Parameters.AddWithValue("@breed", cow.Breed);
            command.Parameters.AddWithValue("@notes", cow.Notes);

            command.ExecuteNonQuery();
        }

        public static List<Cow> GetAllCows()
        {
            var cows = new List<Cow>();

            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = "SELECT * FROM Cows ORDER BY EarTag;";

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                cows.Add(new Cow
                {
                    Id = reader.GetInt32(0),
                    EarTag = reader.GetString(1),
                    Name = reader.IsDBNull(2) ? "" : reader.GetString(2),
                    GroupName = reader.GetString(3),
                    BirthDate = reader.IsDBNull(4) ? "" : reader.GetString(4),
                    Breed = reader.IsDBNull(5) ? "" : reader.GetString(5),
                    Notes = reader.IsDBNull(6) ? "" : reader.GetString(6)
                });
            }

            return cows;
        }

        public static Cow? FindCow(string earTag)
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText =
                "SELECT * FROM Cows WHERE EarTag = @tag;";

            command.Parameters.AddWithValue("@tag", earTag);

            using var reader = command.ExecuteReader();

            if (!reader.Read())
                return null;

            return new Cow
            {
                Id = reader.GetInt32(0),
                EarTag = reader.GetString(1),
                Name = reader.IsDBNull(2) ? "" : reader.GetString(2),
                GroupName = reader.GetString(3),
                BirthDate = reader.IsDBNull(4) ? "" : reader.GetString(4),
                Breed = reader.IsDBNull(5) ? "" : reader.GetString(5),
                Notes = reader.IsDBNull(6) ? "" : reader.GetString(6)
            };
        }

        public static int CountCows()
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = "SELECT COUNT(*) FROM Cows;";

            return Convert.ToInt32(command.ExecuteScalar());
        }
    }
}
