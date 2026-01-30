using System;
using System.Data.Common;

namespace GSA.Dao
{
    public class ConnectionHelper
    {
        private static DbConnection _connection;
        public static DbConnection GetConnection(string inv = null, string connString = null)
        {
            if (_connection == null)
            {
                if (string.IsNullOrWhiteSpace(connString))
                    if (string.IsNullOrWhiteSpace(DbConfig.DbUser) || string.IsNullOrWhiteSpace(DbConfig.DbPassword) ||
                        string.IsNullOrWhiteSpace(DbConfig.DbName) || string.IsNullOrWhiteSpace(DbConfig.DbPort) ||
                        string.IsNullOrWhiteSpace(DbConfig.ServerName))
                        return null;

                var connectionString = connString ?? string.Format("server={0};user={1};password={2};database={3};port={4}",
                    DbConfig.ServerName,
                    DbConfig.DbUser,
                    DbConfig.DbPassword,
                    DbConfig.DbName,
                    DbConfig.DbPort);

                var invariant = DbConfig.Providers[inv ?? DbConfig.DbInvariant];

                //if (invariant == "MySQL")
                //    connectionString = string.Format("{0};compress=true", connectionString);

                try
                {
                    _connection = DbProviderFactories.GetFactory(invariant).CreateConnection();
                    _connection.ConnectionString = connectionString;
                    //_connection = new MySqlConnector.MySqlConnection(connectionString);
                    _connection.Open();

                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    _connection = null;
                }
            }
            //else
            //{
            //    try
            //    {
            //        _connection.Close();
            //        _connection.Open();
            //    }
            //    catch (Exception ex)
            //    {
            //        Console.WriteLine(ex.Message);
            //    }
            //}

            return _connection;
        }
        public static void DeleteConnection()
        {
            try
            {
                if (_connection != null)
                    _connection.Close();

                _connection = null;
            }
            catch (Exception)
            {
            }
        }

        public static DbConnection GetNewInstance()
        {
            if (string.IsNullOrWhiteSpace(DbConfig.DbUser) || string.IsNullOrWhiteSpace(DbConfig.DbPassword) ||
                    string.IsNullOrWhiteSpace(DbConfig.DbName) || string.IsNullOrWhiteSpace(DbConfig.DbPort) ||
                    string.IsNullOrWhiteSpace(DbConfig.ServerName))
                return null;

            var connectionString = string.Format("server={0};user={1};password={2};database={3};port={4}",
                    DbConfig.ServerName,
                    DbConfig.DbUser,
                    DbConfig.DbPassword,
                    DbConfig.DbName,
                    DbConfig.DbPort);

            var invariant = DbConfig.Providers[DbConfig.DbInvariant];

            //if (invariant == "MySQL")
            //    connectionString = string.Format("{0};compress=true", connectionString);

            try
            {
                var connection = DbProviderFactories.GetFactory(invariant).CreateConnection();
                connection.ConnectionString = connectionString;
                //var connection = new MySqlConnector.MySqlConnection(connectionString);
                connection.Open();

                return connection;

            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
