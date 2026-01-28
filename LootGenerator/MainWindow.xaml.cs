using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Windows;
using System.Windows.Controls;

namespace LootGenerator
{
    public partial class MainWindow : Window
    {
        // Классы для данных
        public class Mob
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Description { get; set; }
        }

        public class Item
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Rarity { get; set; }
        }

        public class Drop
        {
            public int Id { get; set; }
            public int MobId { get; set; }
            public int ItemId { get; set; }
            public double Chance { get; set; }
            public string MobName { get; set; }
            public string ItemName { get; set; }
        }

        private Random random = new Random();

        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // Инициализация БД
            DatabaseHelper.Initialize();

            // Загрузка данных
            LoadMobs();
            LoadItems();
            LoadDrops();

            // Настройка ComboBox'ов
            cbMobs.ItemsSource = GetMobs();
            cbDropMob.ItemsSource = GetMobs();
            cbDropItem.ItemsSource = GetItems();
            cbRarity.SelectedIndex = 0;
        }

        // === ЗАГРУЗКА ДАННЫХ ===

        private void LoadMobs()
        {
            var mobs = new List<Mob>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SQLiteCommand("SELECT * FROM Mobs", conn);
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    mobs.Add(new Mob
                    {
                        Id = reader.GetInt32(0),
                        Name = reader.GetString(1),
                        Description = reader.IsDBNull(2) ? "" : reader.GetString(2)
                    });
                }
            }
            dgMobs.ItemsSource = mobs;
        }

        private void LoadItems()
        {
            var items = new List<Item>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SQLiteCommand("SELECT * FROM Items", conn);
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    items.Add(new Item
                    {
                        Id = reader.GetInt32(0),
                        Name = reader.GetString(1),
                        Rarity = reader.IsDBNull(2) ? "" : reader.GetString(2)
                    });
                }
            }
            dgItems.ItemsSource = items;
        }

        private void LoadDrops()
        {
            var drops = new List<Drop>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SQLiteCommand(@"
                    SELECT d.*, m.Name as MobName, i.Name as ItemName 
                    FROM Drops d
                    JOIN Mobs m ON d.MobId = m.Id
                    JOIN Items i ON d.ItemId = i.Id", conn);
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    drops.Add(new Drop
                    {
                        Id = reader.GetInt32(0),
                        MobId = reader.GetInt32(1),
                        ItemId = reader.GetInt32(2),
                        Chance = reader.GetDouble(3),
                        MobName = reader.GetString(4),
                        ItemName = reader.GetString(5)
                    });
                }
            }
            dgDrops.ItemsSource = drops;
        }

        private List<Mob> GetMobs()
        {
            var mobs = new List<Mob>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SQLiteCommand("SELECT * FROM Mobs", conn);
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    mobs.Add(new Mob
                    {
                        Id = reader.GetInt32(0),
                        Name = reader.GetString(1),
                        Description = reader.IsDBNull(2) ? "" : reader.GetString(2)
                    });
                }
            }
            return mobs;
        }

        private List<Item> GetItems()
        {
            var items = new List<Item>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SQLiteCommand("SELECT * FROM Items", conn);
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    items.Add(new Item
                    {
                        Id = reader.GetInt32(0),
                        Name = reader.GetString(1),
                        Rarity = reader.IsDBNull(2) ? "" : reader.GetString(2)
                    });
                }
            }
            return items;
        }

        // === МОБЫ ===

        private void btnAddMob_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMobName.Text))
            {
                MessageBox.Show("Введите название моба");
                return;
            }

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SQLiteCommand("INSERT INTO Mobs (Name, Description) VALUES (@name, @desc)", conn);
                cmd.Parameters.AddWithValue("@name", txtMobName.Text);
                cmd.Parameters.AddWithValue("@desc", txtMobDesc.Text);
                cmd.ExecuteNonQuery();
            }

            LoadMobs();
            cbMobs.ItemsSource = GetMobs();
            cbDropMob.ItemsSource = GetMobs();
            txtMobName.Text = "";
            txtMobDesc.Text = "";
        }

        private void dgMobs_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgMobs.SelectedItem is Mob selected)
            {
                txtMobName.Text = selected.Name;
                txtMobDesc.Text = selected.Description;
            }
        }

        private void btnUpdateMob_Click(object sender, RoutedEventArgs e)
        {
            if (dgMobs.SelectedItem is Mob selected)
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    var cmd = new SQLiteCommand("UPDATE Mobs SET Name = @name, Description = @desc WHERE Id = @id", conn);
                    cmd.Parameters.AddWithValue("@id", selected.Id);
                    cmd.Parameters.AddWithValue("@name", txtMobName.Text);
                    cmd.Parameters.AddWithValue("@desc", txtMobDesc.Text);
                    cmd.ExecuteNonQuery();
                }

                LoadMobs();
                cbMobs.ItemsSource = GetMobs();
                cbDropMob.ItemsSource = GetMobs();
            }
        }

        private void btnDeleteMob_Click(object sender, RoutedEventArgs e)
        {
            if (dgMobs.SelectedItem is Mob selected)
            {
                var result = MessageBox.Show($"Удалить моба '{selected.Name}'?", "Подтверждение",
                    MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    using (var conn = DatabaseHelper.GetConnection())
                    {
                        conn.Open();
                        var cmd = new SQLiteCommand("DELETE FROM Mobs WHERE Id = @id", conn);
                        cmd.Parameters.AddWithValue("@id", selected.Id);
                        cmd.ExecuteNonQuery();
                    }

                    LoadMobs();
                    cbMobs.ItemsSource = GetMobs();
                    cbDropMob.ItemsSource = GetMobs();
                }
            }
        }

        // === ПРЕДМЕТЫ ===

        private void btnAddItem_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtItemName.Text))
            {
                MessageBox.Show("Введите название предмета");
                return;
            }

            string rarity = (cbRarity.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Обычный";

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SQLiteCommand("INSERT INTO Items (Name, Rarity) VALUES (@name, @rarity)", conn);
                cmd.Parameters.AddWithValue("@name", txtItemName.Text);
                cmd.Parameters.AddWithValue("@rarity", rarity);
                cmd.ExecuteNonQuery();
            }

            LoadItems();
            cbDropItem.ItemsSource = GetItems();
            txtItemName.Text = "";
        }

        private void dgItems_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgItems.SelectedItem is Item selected)
            {
                txtItemName.Text = selected.Name;
                // Найти и выбрать соответствующую редкость в ComboBox
                foreach (ComboBoxItem item in cbRarity.Items)
                {
                    if (item.Content?.ToString() == selected.Rarity)
                    {
                        cbRarity.SelectedItem = item;
                        break;
                    }
                }
            }
        }

        private void btnUpdateItem_Click(object sender, RoutedEventArgs e)
        {
            if (dgItems.SelectedItem is Item selected)
            {
                string rarity = (cbRarity.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Обычный";

                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    var cmd = new SQLiteCommand("UPDATE Items SET Name = @name, Rarity = @rarity WHERE Id = @id", conn);
                    cmd.Parameters.AddWithValue("@id", selected.Id);
                    cmd.Parameters.AddWithValue("@name", txtItemName.Text);
                    cmd.Parameters.AddWithValue("@rarity", rarity);
                    cmd.ExecuteNonQuery();
                }

                LoadItems();
                cbDropItem.ItemsSource = GetItems();
            }
        }

        private void btnDeleteItem_Click(object sender, RoutedEventArgs e)
        {
            if (dgItems.SelectedItem is Item selected)
            {
                var result = MessageBox.Show($"Удалить предмет '{selected.Name}'?", "Подтверждение",
                    MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    using (var conn = DatabaseHelper.GetConnection())
                    {
                        conn.Open();
                        var cmd = new SQLiteCommand("DELETE FROM Items WHERE Id = @id", conn);
                        cmd.Parameters.AddWithValue("@id", selected.Id);
                        cmd.ExecuteNonQuery();
                    }

                    LoadItems();
                    cbDropItem.ItemsSource = GetItems();
                }
            }
        }

        // === ДРОП ===

        private void btnAddDrop_Click(object sender, RoutedEventArgs e)
        {
            if (cbDropMob.SelectedItem is Mob mob && cbDropItem.SelectedItem is Item item)
            {
                if (!double.TryParse(txtDropChance.Text, out double chance) || chance < 0 || chance > 100)
                {
                    MessageBox.Show("Введите корректный шанс (0-100)");
                    return;
                }

                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    var cmd = new SQLiteCommand("INSERT INTO Drops (MobId, ItemId, Chance) VALUES (@mobId, @itemId, @chance)", conn);
                    cmd.Parameters.AddWithValue("@mobId", mob.Id);
                    cmd.Parameters.AddWithValue("@itemId", item.Id);
                    cmd.Parameters.AddWithValue("@chance", chance);
                    cmd.ExecuteNonQuery();
                }

                LoadDrops();
                txtDropChance.Text = "10";
            }
            else
            {
                MessageBox.Show("Выберите моба и предмет");
            }
        }

        private void btnDeleteDrop_Click(object sender, RoutedEventArgs e)
        {
            if (dgDrops.SelectedItem is Drop selected)
            {
                var result = MessageBox.Show($"Удалить дроп '{selected.ItemName}' у моба '{selected.MobName}'?",
                    "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    using (var conn = DatabaseHelper.GetConnection())
                    {
                        conn.Open();
                        var cmd = new SQLiteCommand("DELETE FROM Drops WHERE Id = @id", conn);
                        cmd.Parameters.AddWithValue("@id", selected.Id);
                        cmd.ExecuteNonQuery();
                    }

                    LoadDrops();
                }
            }
        }

        // === СИМУЛЯЦИЯ ===

        private void btnRunSimulation_Click(object sender, RoutedEventArgs e)
        {
            var selectedMob = cbMobs.SelectedItem as Mob;
            if (selectedMob == null)
            {
                MessageBox.Show("Выберите моба");
                return;
            }

            if (!int.TryParse(txtAttempts.Text, out int attempts) || attempts <= 0)
            {
                MessageBox.Show("Введите корректное количество попыток");
                return;
            }

            // Загружаем лут выбранного моба
            var mobLoot = new List<Drop>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SQLiteCommand(@"
                    SELECT d.*, m.Name as MobName, i.Name as ItemName 
                    FROM Drops d
                    JOIN Mobs m ON d.MobId = m.Id
                    JOIN Items i ON d.ItemId = i.Id
                    WHERE d.MobId = @mobId", conn);
                cmd.Parameters.AddWithValue("@mobId", selectedMob.Id);
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    mobLoot.Add(new Drop
                    {
                        Id = reader.GetInt32(0),
                        MobId = reader.GetInt32(1),
                        ItemId = reader.GetInt32(2),
                        Chance = reader.GetDouble(3),
                        MobName = reader.GetString(4),
                        ItemName = reader.GetString(5)
                    });
                }
            }

            dgMobLoot.ItemsSource = mobLoot;

            if (mobLoot.Count == 0)
            {
                txtResults.Text = "У этого моба нет лута!";
                return;
            }

            // Симуляция
            bool usePseudoRandom = chkPseudoRandom.IsChecked == true;
            var results = new Dictionary<string, int>();

            foreach (var drop in mobLoot)
            {
                results[drop.ItemName] = 0;
            }

            for (int i = 0; i < attempts; i++)
            {
                foreach (var drop in mobLoot)
                {
                    double chance = drop.Chance;

                    if (usePseudoRandom)
                    {
                        // Псевдорандом: увеличиваем шанс после неудачных попыток
                        chance = Math.Min(drop.Chance * (i + 1), 100);
                    }

                    if (random.NextDouble() * 100 < chance)
                    {
                        results[drop.ItemName]++;
                    }
                }
            }

            // Вывод результатов
            string output = $"=== РЕЗУЛЬТАТЫ СИМУЛЯЦИИ ===\n";
            output += $"Моб: {selectedMob.Name}\n";
            output += $"Попыток: {attempts}\n";
            output += $"Тип рандома: {(usePseudoRandom ? "Псевдорандом" : "Обычный")}\n";
            output += $"================================\n\n";

            double totalChance = 0;
            foreach (var drop in mobLoot)
            {
                int count = results[drop.ItemName];
                double actualChance = (double)count / attempts * 100;
                double avgKills = drop.Chance > 0 ? 100 / drop.Chance : 0;

                output += $"📦 {drop.ItemName}\n";
                output += $"   Шанс: {drop.Chance:F2}%\n";
                output += $"   Выпало: {count} раз\n";
                output += $"   Фактический шанс: {actualChance:F2}%\n";
                output += $"   Среднее убийств для получения: {avgKills:F1}\n\n";

                totalChance += drop.Chance;
            }

            output += $"📊 ОБЩАЯ СТАТИСТИКА:\n";
            output += $"   Всего предметов: {mobLoot.Count}\n";
            output += $"   Общий шанс дропа: {totalChance:F2}%\n";

            txtResults.Text = output;
        }

        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            txtResults.Text = "";
        }
    }
}