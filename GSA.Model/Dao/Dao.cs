using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;

namespace GSA.Dao
{
    public abstract class Dao<T>
    {
        protected DbConnection Connection; 
        protected DbCommand Request;
        protected DbDataAdapter Adapter;
        protected DbDataReader Reader;
        protected DataTable Table;
        protected bool OwnAction = true;
        protected string TableName = string.Empty;
        protected string AutoIncrementFunction = string.Empty;
        protected string CurrentDateFunction = string.Empty;

        public Dao(DbConnection connection = null)
        {
            try
            {
                Connection = connection ?? ConnectionHelper.GetConnection();
                InitProperties();
            }
            catch (Exception)
            {
            }
        }

        void InitProperties()
        {
            Request = Connection.CreateCommand();

            AutoIncrementFunction = DbConfig.AutoIncrementFunctions[DbConfig.DbInvariant ?? "MySQL"];
            CurrentDateFunction = DbConfig.CurrentDateFunctions[DbConfig.DbInvariant ?? "MySQL"];

            //Adapter = DbProviderFactories.GetFactory(DbConfig.Providers[DbConfig.DbInvariant]).CreateDataAdapter();

            Table = new DataTable();

            if (Connection.State == ConnectionState.Closed)
                Connection.Open();
        }

        public void UseNewConnection()
        {
            Connection = ConnectionHelper.GetNewInstance();
            InitProperties();
        }

        public abstract int Add(T obj);
        public abstract int Update(T obj, T oldObj);
        public abstract int Delete(T obj);
        protected abstract Dictionary<string, object> Map(DbDataReader reader);
    }
}
