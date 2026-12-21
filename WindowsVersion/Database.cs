using Microsoft.Data.Sqlite;
using System;
using System.IO;

namespace DairyHerdManager.Windows
{
    public static class Database
    {
        private static readonly string Folder =
            Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "DairyHerdManager");

        private static readonly string DatabasePath =
            Path.Combine(Folder, "DairyHerdManager.db");

        private static readonly string ConnectionString =
            $"Data Source={DatabasePath}";

        public static void Initialize()
        {
            Directory.CreateDirectory(Folder);

            using var connection =
                new SqliteConnection(ConnectionString);

            connection.Open();

            string sql = @"

                CREATE TABLE IF NOT EXISTS Cows (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    EarTag TEXT NOT NULL UNIQUE,
                    Name TEXT,
                    GroupName TEXT NOT NULL,
                    BirthDate TEXT,
                    Breed TEXT,
                    Notes TEXT
                );

                CREATE TABLE IF NOT EXISTS MilkRecords (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    CowId INTEGER NOT NULL,
                    RecordDate TEXT NOT NULL,
                    MorningMilk REAL DEFAULT 0,
                    EveningMilk REAL DEFAULT 0,
                    FOREIGN KEY (CowId) REFERENCES Cows(Id)
                );

                CREATE TABLE IF NOT EXISTS BreedingRecords (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    CowId INTEGER NOT NULL,
                    InseminationDate TEXT NOT NULL,
                    BullName TEXT,
                    PregnancyCheckDate TEXT,
                    PregnancyStatus TEXT DEFAULT 'غير مفحوص',
                    ExpectedCalvingDate TEXT,
                    FOREIGN KEY (CowId) REFERENCES Cows(Id)
                );

                CREATE TABLE IF NOT EXISTS HealthRecords (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    CowId INTEGER NOT NULL,
                    RecordDate TEXT NOT NULL,
                    Diagnosis TEXT,
                    Treatment TEXT,
                    Vaccine TEXT,
                    Notes TEXT,
                    FOREIGN KEY (CowId) REFERENCES Cows(Id)
                );

                CREATE TABLE IF NOT EXISTS CalvingRecords (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    CowId INTEGER NOT NULL,
                    CalvingDate TEXT NOT NULL,
                    CalfTag TEXT,
                    CalfSex TEXT,
                    Notes TEXT,
                    FOREIGN KEY (CowId) REFERENCES Cows(Id)
                );

                CREATE TABLE IF NOT EXISTS VaccinationReminders (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    CowId INTEGER NOT NULL,
                    VaccineName TEXT NOT NULL,
                    DueDate TEXT NOT NULL,
                    IsCompleted INTEGER DEFAULT 0,
                    FOREIGN KEY (CowId) REFERENCES Cows(Id)
                );

                CREATE TABLE IF NOT EXISTS FeedingRecords (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    GroupName TEXT NOT NULL,
                    FeedName TEXT NOT NULL,
                    RecordDate TEXT NOT NULL,
                    QuantityKg REAL NOT NULL,
                    Notes TEXT
                );

            ";

            using var command = connection.CreateCommand();
            command.CommandText = sql;
            command.ExecuteNonQuery();
        }

        public static string GetDatabasePath()
        {
            return DatabasePath;
        }
    }
}
