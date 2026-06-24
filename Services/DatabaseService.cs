using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace CybersecurityawarenessbotWPF.Services
{
    public class DatabaseService
    {
        private string connectionString =
            "server=localhost;database=CybersecurityBotDB;uid=root;pwd=Muanogadavha@12;";

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }

        // Add Task
        public void AddTask(string title)
        {
            using (MySqlConnection conn = GetConnection())
            {
                conn.Open();

                string query = "INSERT INTO Tasks (Title, Completed) VALUES (@title, false)";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@title", title);

                cmd.ExecuteNonQuery();
            }
        }

        // View Tasks
        public List<string> GetTasks()
        {
            List<string> tasks = new List<string>();

            using (MySqlConnection conn = GetConnection())
            {
                conn.Open();

                string query = "SELECT Title, Completed FROM Tasks";

                MySqlCommand cmd = new MySqlCommand(query, conn);

                MySqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    string title = reader.GetString("Title");
                    bool completed = reader.GetBoolean("Completed");

                    string status = completed ? "✅ Completed" : "❌ Pending";

                    tasks.Add(title + " (" + status + ")");
                }
            }

            return tasks;
        }

        // Complete Task
        public void CompleteTask(string title)
        {
            using (MySqlConnection conn = GetConnection())
            {
                conn.Open();

                string query = "UPDATE Tasks SET Completed = true WHERE Title = @title";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@title", title);

                cmd.ExecuteNonQuery();
            }
        }

        // Delete Task
        public void DeleteTask(string title)
        {
            using (MySqlConnection conn = GetConnection())
            {
                conn.Open();

                string query = "DELETE FROM Tasks WHERE Title = @title";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@title", title);

                cmd.ExecuteNonQuery();
            }
        }
    }
}