//Database.cs
using Npgsql;
using System;

namespace School
{
    public class Database
    {
        private static Database instance;
        static private string parameters;
        public NpgsqlConnection connection;
        static string password;
        static string login;
        public static Database GetInstance()
        {
            if (instance is null)
            {
                instance = new Database();
            }
            return instance;
        }
        private Database()
        {
            if (parameters is null)
            {
                throw new Exception("Параметры подключения не заполнены!");
            }
            connection = new NpgsqlConnection(parameters);
            try
            {
                connection.Open();
            }
            catch (Exception ex)
            {
                Clear();
                throw ex;
            }
        }
        static public void SetParameters(string login, string password, string databese,
            string server = "localhost", int port = 5433)
        {
            Database.password = password;
            Database.login = login;
            var csb = new NpgsqlConnectionStringBuilder
            {
                Host = server,
                Port = port,
                Username = login,
                Password = password,
                Database = databese,
                Pooling = false
            };
            parameters = csb.ConnectionString;
        }
        public void SetPassword(string password)
        {
            Database.password = password;
        }
        public bool CheckPassword(string password)
        {
            return Database.password.Equals(password);
        }
        public bool CheckLogin(string login)
        {
            return Database.login.Equals(login);
        }
        public void Clear()
        {
            parameters = password = login = null;
            instance = null;
            if (connection is null) return;
            if (connection.State != System.Data.ConnectionState.Closed)
                connection.Close();
            connection = null;
        }
    }
}
