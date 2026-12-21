using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;

namespace DairyHerdManager.Windows
{
    public class BreedingRecord
    {
        public int Id { get; set; }
        public int CowId { get; set; }
        public string CowNumber { get; set; } = "";
        public DateTime InseminationDate { get; set; }
        public string? BullOrSemenCode { get; set; }
        public DateTime? FirstPregnancyCheck { get; set; }
        public string PregnancyStatus { get; set; } = "لم يُفحص";
        public DateTime? ExpectedCalvingDate { get; set; }
        public DateTime? DryOffDate { get; set; }
        public string? Notes { get; set; }
    }

    public class BreedingService
    {
        private readonly string _connectionString;

        public BreedingService(string? connectionString = null)
        {
            _connectionString = connectionString ??
                new SqliteConnectionStringBuilder
                {
                    DataSource = System.IO.Path.Combine(
                        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                        "DairyHerdManager",
                        "herd.db")
                }.ToString();
        }

        public void AddInsemination(
            int cowId,
            DateTime inseminationDate,
            string? bullOrSemenCode = null,
            string? notes = null)
        {
            DateTime firstCheck = inseminationDate.AddDays(45);
            DateTime expectedCalving = inseminationDate.AddDays(283);
            DateTime dryOff = expectedCalving.AddDays(-60);

            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = @"
INSERT INTO BreedingRecords
(CowId, InseminationDate, BullOrSemenCode, FirstPregnancyCheck,
 PregnancyStatus, ExpectedCalvingDate, DryOffDate, Notes)
VALUES
($cowId, $inseminationDate, $bullCode, $firstCheck,
 $status, $expectedCalving, $dryOff, $notes);";

            command.Parameters.AddWithValue("$cowId", cowId);
            command.Parameters.AddWithValue("$inseminationDate", inseminationDate.ToString("yyyy-MM-dd"));
            command.Parameters.AddWithValue("$bullCode", (object?)bullOrSemenCode ?? DBNull.Value);
            command.Parameters.AddWithValue("$firstCheck", firstCheck.ToString("yyyy-MM-dd"));
            command.Parameters.AddWithValue("$status", "لم يُفحص");
            command.Parameters.AddWithValue("$expectedCalving", expectedCalving.ToString("yyyy-MM-dd"));
            command.Parameters.AddWithValue("$dryOff", dryOff.ToString("yyyy-MM-dd"));
            command.Parameters.AddWithValue("$notes", (object?)notes ?? DBNull.Value);

            command.ExecuteNonQuery();
        }

        public void UpdatePregnancyStatus(int recordId, string pregnancyStatus, DateTime? checkDate = null)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = @"
UPDATE BreedingRecords
SET PregnancyStatus = $status,
    FirstPregnancyCheck = COALESCE($checkDate, FirstPregnancyCheck)
WHERE Id = $id;";

            command.Parameters.AddWithValue("$status", pregnancyStatus);
            command.Parameters.AddWithValue(
                "$checkDate",
                checkDate.HasValue
                    ? (object)checkDate.Value.ToString("yyyy-MM-dd")
                    : DBNull.Value);
            command.Parameters.AddWithValue("$id", recordId);
            command.ExecuteNonQuery();
        }

        public List<BreedingRecord> GetAllRecords()
        {
            var records = new List<BreedingRecord>();

            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = @"
SELECT br.Id, br.CowId, COALESCE(c.EarTag, '') AS CowNumber,
       br.InseminationDate, br.BullOrSemenCode, br.FirstPregnancyCheck,
       br.PregnancyStatus, br.ExpectedCalvingDate, br.DryOffDate, br.Notes
FROM BreedingRecords br
LEFT JOIN Cows c ON c.Id = br.CowId
ORDER BY br.InseminationDate DESC;";

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                records.Add(new BreedingRecord
                {
                    Id = reader.GetInt32(0),
                    CowId = reader.GetInt32(1),
                    CowNumber = reader.GetString(2),
                    InseminationDate = DateTime.Parse(reader.GetString(3)),
                    BullOrSemenCode = reader.IsDBNull(4) ? null : reader.GetString(4),
                    FirstPregnancyCheck = reader.IsDBNull(5) ? null : DateTime.Parse(reader.GetString(5)),
                    PregnancyStatus = reader.IsDBNull(6) ? "لم يُفحص" : reader.GetString(6),
                    ExpectedCalvingDate = reader.IsDBNull(7) ? null : DateTime.Parse(reader.GetString(7)),
                    DryOffDate = reader.IsDBNull(8) ? null : DateTime.Parse(reader.GetString(8)),
                    Notes = reader.IsDBNull(9) ? null : reader.GetString(9)
                });
            }

            return records;
        }
    }
}
