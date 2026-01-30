using GSA.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;

namespace GSA.Dao
{
    public class ProvinceDao : Dao<Province>
    {
        public ProvinceDao(DbConnection connection = null) : base(connection)
        {
        }

        public override int Add(Province province)
        {
            return 0;
        }

        public override int Update(Province province, Province old)
        {
            return Add(province);
        }

        public override int Delete(Province obj)
        {
            return 0;
        }

        protected override Dictionary<string, object> Map(DbDataReader row)
        {
            return new Dictionary<string, object>()
            {
                { "id", row["id"] },
                { "nom", row["nom"] },
                { "surface", row["surface"] },
                { "map", row["map"] }
            };
        }
        
        private Province Create(Dictionary<string, object> row, bool withZones = false)
        {
            var province = new Province()
            {
                Id = int.Parse(row["id"].ToString()),
                Nom = row["nom"].ToString(),
                Superficie = double.Parse(row["surface"].ToString()),
                //Map = row["map"].ToString()
            };

            if (withZones)
                province.Zones = new TerritoireDao(Connection).GetAll(province);

            return province;
        }

        public Province Get(int id)
        {
            Province province = null;
            Dictionary<string, object> _province = null;

            try
            {
                Request.CommandText = "select * " +
                    "from province " +
                    "where id = @v_id";
                
                Request.Parameters.Add(DbUtil.CreateParameter(Request, "@v_id", DbType.Int32, id));

                Reader = Request.ExecuteReader();

                if (Reader.HasRows && Reader.Read())
                    _province = Map(Reader);

                Reader.Close();

                if (_province != null)
                    province = Create(_province, false);
            }
            catch (Exception)
            {
                if (Reader != null && !Reader.IsClosed)
                    Reader.Close();
            }

            return province;
        }

        public async Task<Province> GetAsync(int id)
        {
            Province province = null;
            Dictionary<string, object> _province = null;

            try
            {
                Request.CommandText = "select * " +
                    "from province " +
                    "where id = @v_id";

                Request.Parameters.Add(DbUtil.CreateParameter(Request, "@v_id", DbType.Int32, id));

                Reader = await Request.ExecuteReaderAsync();

                if (Reader.HasRows && Reader.Read())
                    _province = Map(Reader);

                Reader.Close();

                if (_province != null)
                    province = Create(_province, false);
            }
            catch (Exception)
            {
                if (Reader != null && !Reader.IsClosed)
                    Reader.Close();
            }

            return province;
        }

        public async Task<string> GetMapAsync(Province province)
        {
            try
            {
                Request.CommandText = "select map " +
                    "from province " +
                    "where id = @v_id";

                Request.Parameters.Add(DbUtil.CreateParameter(Request, "@v_id", DbType.Int32, province.Id));

                var map = await Request.ExecuteScalarAsync();
                return map.ToString();
            }
            catch (Exception)
            {
                if (Reader != null && !Reader.IsClosed)
                    Reader.Close();
            }

            return string.Empty;
        }

        public async Task<List<Province>> GetAllAsync(bool withZones = false)
        {
            var provinces = new List<Province>();
            var _provinces = new List<Dictionary<string, object>>();

            try
            {
                Request.CommandText = "select * " +
                    "from province " +
                    "order by nom desc";

                Reader = await Request.ExecuteReaderAsync();

                if (Reader.HasRows)
                    while (await Reader.ReadAsync())
                        _provinces.Add(Map(Reader));

                Reader.Close();

                foreach (var row in _provinces)
                    provinces.Add(Create(row, withZones));

            }
            catch (Exception)
            {
            }

            return provinces;
        }

    }
}
