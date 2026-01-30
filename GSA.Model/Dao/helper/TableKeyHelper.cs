using GSA.Model.App;
using System;
using System.Data;
using System.Security.Cryptography;
using System.Text;

namespace GSA.Dao.Helper
{
    public class TableKeyHelper
    {
        public static string GetKey(string tableName, bool dependsToEtab = true)
        {
            try
            {
                var connection = ConnectionHelper.GetConnection();

                var request = connection.CreateCommand();

                request.CommandText = "get_etab_table_key";
                request.CommandType = CommandType.StoredProcedure;

                request.Parameters.Add(DbUtil.CreateParameter(request, "@v_etab_id", DbType.String, dependsToEtab ? AppConfig.EtablissementId : string.Empty));
                request.Parameters.Add(DbUtil.CreateParameter(request, "@v_table_name", DbType.String, tableName));

                return request.ExecuteScalar().ToString();
                
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }

        public static string GenerateKey(string tableName, string add = "")
        {
            var user = AppConfig.CurrentUser;
            var random = new Random();
            var key = AppConfig.EtablissementId + (user?.Id ?? "Mub") + tableName + DateTime.Now.ToUniversalTime().ToLongDateString() + " " + DateTime.Now.ToUniversalTime().ToLongTimeString() + add + random.Next(0, 10000);

            var md5 = MD5.Create();

            byte[] data = md5.ComputeHash(Encoding.UTF8.GetBytes(key));

            StringBuilder sBuilder = new StringBuilder();

            for (int i = 0; i < data.Length; i++)
            {
                sBuilder.Append(data[i].ToString("x2"));
            }

            return sBuilder.ToString().ToUpper();
        }

    }
}
