using System;
using System.Data.SQLite;
using System.IO;

namespace LootGenerator
{
    public static class DatabaseHelper
    {
        private static string _databasePath = "loot_generator.db";
        private static string _connectionString = $"Data Source={_databasePath};Version=3;";

        public static void Initialize()
        {
            if (!File.Exists(_databasePath))
            {
                SQLiteConnection.CreateFile(_databasePath);
                CreateTables();
                AddSampleData();
            }
        }

        private static void CreateTables()
        {
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();

                // Таблица мобов
                string createMobs = @"
                    CREATE TABLE Mobs (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT NOT NULL,
                        Description TEXT
                    )";

                // Таблица предметов
                string createItems = @"
                    CREATE TABLE Items (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT NOT NULL,
                        Rarity TEXT
                    )";

                // Таблица дропа (моб → предмет)
                string createDrops = @"
                    CREATE TABLE Drops (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        MobId INTEGER,
                        ItemId INTEGER,
                        Chance REAL,
                        FOREIGN KEY (MobId) REFERENCES Mobs(Id),
                        FOREIGN KEY (ItemId) REFERENCES Items(Id)
                    )";

                new SQLiteCommand(createMobs, conn).ExecuteNonQuery();
                new SQLiteCommand(createItems, conn).ExecuteNonQuery();
                new SQLiteCommand(createDrops, conn).ExecuteNonQuery();
            }
        }

        private static void AddSampleData()
        {
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();

                // Тестовые мобы
                string[] mobs = {
                    "INSERT INTO Mobs (Name, Description) VALUES ('Гоблин', 'Маленький разбойник')",
                    "INSERT INTO Mobs (Name, Description) VALUES ('Орк', 'Большой воин')",
                    "INSERT INTO Mobs (Name, Description) VALUES ('Скелет', 'Нежить')"
                };

                // Тестовые предметы
                string[] items = {
                    "INSERT INTO Items (Name, Rarity) VALUES ('Золотая монета', 'Обычный')",
                    "INSERT INTO Items (Name, Rarity) VALUES ('Кинжал', 'Обычный')",
                    "INSERT INTO Items (Name, Rarity) VALUES ('Топор', 'Редкий')",
                    "INSERT INTO Items (Name, Rarity) VALUES ('Эликсир', 'Редкий')"
                };

                foreach (var sql in mobs) new SQLiteCommand(sql, conn).ExecuteNonQuery();
                foreach (var sql in items) new SQLiteCommand(sql, conn).ExecuteNonQuery();

                // Тестовый дроп
                string[] drops = {
                    "INSERT INTO Drops (MobId, ItemId, Chance) VALUES (1, 1, 80.0)",  // Гоблин → монета
                    "INSERT INTO Drops (MobId, ItemId, Chance) VALUES (1, 2, 25.5)",  // Гоблин → кинжал
                    "INSERT INTO Drops (MobId, ItemId, Chance) VALUES (2, 3, 15.0)",  // Орк → топор
                    "INSERT INTO Drops (MobId, ItemId, Chance) VALUES (2, 1, 60.0)",  // Орк → монета
                    "INSERT INTO Drops (MobId, ItemId, Chance) VALUES (3, 4, 5.5)"    // Скелет → эликсир
                };

                foreach (var sql in drops) new SQLiteCommand(sql, conn).ExecuteNonQuery();
            }
        }

        public static SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(_connectionString);
        }
    }
}