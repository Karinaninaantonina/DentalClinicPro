using System;
using System.Configuration;
using System.Data;
using MySql.Data.MySqlClient;

namespace DentalClinicPro
{
    /// <summary>
    /// Простий клас для роботи з базою даних MySQL.
    /// Рядок підключення зберігається в App.config (ключ "DentalDb").
    /// </summary>
    public static class Database
    {
        // Рядок підключення читається з App.config, тому логін і пароль
        // можна змінити без редагування програмного коду
        public static string ConnectionString
        {
            get { return ConfigurationManager.ConnectionStrings["DentalDb"].ConnectionString; }
        }

        // Створює нове (ще не відкрите) підключення
        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(ConnectionString);
        }

        // Створює параметр SQL-запиту. null перетворюється на DBNull
        public static MySqlParameter P(string name, object value)
        {
            return new MySqlParameter(name, value ?? DBNull.Value);
        }

        // Виконує SELECT і повертає результат у вигляді DataTable
        public static DataTable GetTable(string sql, params MySqlParameter[] parameters)
        {
            DataTable table = new DataTable();
            using (MySqlConnection connection = GetConnection())
            using (MySqlCommand command = new MySqlCommand(sql, connection))
            {
                command.Parameters.AddRange(parameters);
                using (MySqlDataAdapter adapter = new MySqlDataAdapter(command))
                {
                    adapter.Fill(table);
                }
            }
            return table;
        }

        // Виконує INSERT, UPDATE або DELETE. Повертає кількість змінених рядків
        public static int Execute(string sql, params MySqlParameter[] parameters)
        {
            using (MySqlConnection connection = GetConnection())
            using (MySqlCommand command = new MySqlCommand(sql, connection))
            {
                command.Parameters.AddRange(parameters);
                connection.Open();
                return command.ExecuteNonQuery();
            }
        }

        // Виконує INSERT і повертає ідентифікатор нового запису
        public static int Insert(string sql, params MySqlParameter[] parameters)
        {
            using (MySqlConnection connection = GetConnection())
            using (MySqlCommand command = new MySqlCommand(sql, connection))
            {
                command.Parameters.AddRange(parameters);
                connection.Open();
                command.ExecuteNonQuery();
                return (int)command.LastInsertedId;
            }
        }

        // Повертає одне значення (наприклад, COUNT(*) або SUM(...))
        public static object GetValue(string sql, params MySqlParameter[] parameters)
        {
            using (MySqlConnection connection = GetConnection())
            using (MySqlCommand command = new MySqlCommand(sql, connection))
            {
                command.Parameters.AddRange(parameters);
                connection.Open();
                return command.ExecuteScalar();
            }
        }

        // Перевірка, чи доступний сервер MySQL
        public static bool TestConnection(out string error)
        {
            error = "";
            try
            {
                using (MySqlConnection connection = GetConnection())
                {
                    connection.Open();
                }
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }
    }
}
