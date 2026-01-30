using GSA.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;

namespace GSA.Dao
{
    public class TerritoireDao : Dao<Territoire>
    {
        public TerritoireDao(DbConnection connection = null) : base(connection)
        {
        }

        public override int Add(Territoire territoire)
        {
            return 0;
        }

        public override int Update(Territoire territoire, Territoire old)
        {
            return Add(territoire);
        }

        public override int Delete(Territoire obj)
        {
            return 0;
        }

        protected override Dictionary<string, object> Map(DbDataReader row)
        {
            return new Dictionary<string, object>()
            {
                { "id", row["id"] },
                { "nom", row["nom"] },
                { "type", row["type"] },
                { "province_id", row["province_id"] }
            };
        }
        
        private Territoire Create(Dictionary<string, object> row, bool withProvince, bool withCommunes)
        {
            var territoire = new Territoire()
            {
                Id = int.Parse(row["id"].ToString()),
                Nom = row["nom"].ToString(),
                Type = DbUtil.ToZoneType(row["type"].ToString())
            };

            if (withProvince)
                territoire.Province = new ProvinceDao(Connection).Get(int.Parse(row["province_id"].ToString()));

            if (withCommunes)
                territoire.Communes = new CommuneDao(Connection).GetAll(territoire);

            return territoire;
        }

        public Territoire Get(int id)
        {
            Territoire territoire = null;
            Dictionary<string, object> _territoire = null;

            try
            {
                Request.CommandText = "select * " +
                    "from territoire " +
                    "where id = @v_id";
                
                Request.Parameters.Add(DbUtil.CreateParameter(Request, "@v_id", DbType.Int32, id));

                Reader = Request.ExecuteReader();

                if (Reader.HasRows && Reader.Read())
                    _territoire = Map(Reader);

                Reader.Close();

                if (_territoire != null)
                    territoire = Create(_territoire, true, false);
            }
            catch (Exception)
            {
                if (Reader != null && !Reader.IsClosed)
                    Reader.Close();
            }

            return territoire;
        }

        public async Task<Territoire> GetAsync(int id)
        {
            Territoire territoire = null;
            Dictionary<string, object> _territoire = null;

            try
            {
                Request.CommandText = "select * " +
                    "from territoire " +
                    "where id = @v_id";

                Request.Parameters.Add(DbUtil.CreateParameter(Request, "@v_id", DbType.Int32, id));

                Reader = await Request.ExecuteReaderAsync();

                if (Reader.HasRows && Reader.Read())
                    _territoire = Map(Reader);

                Reader.Close();

                if (_territoire != null)
                    territoire = Create(_territoire, true, false);
            }
            catch (Exception)
            {
                if (Reader != null && !Reader.IsClosed)
                    Reader.Close();
            }

            return territoire;
        }

        public async Task<string> GetMapAsync(Territoire territoire)
        {
            try
            {
                Request.CommandText = "select map " +
                    "from territoire " +
                    "where id = @v_id";

                Request.Parameters.Add(DbUtil.CreateParameter(Request, "@v_id", DbType.Int32, territoire.Id));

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

        public async Task<Territoire> GetAsync(string nom)
        {
            Territoire territoire = null;
            Dictionary<string, object> _territoire = null;

            try
            {
                Request.CommandText = "select U.* " +
                    "from " +
                    "(" +
                    "(" +
                    "select T.*, 1 prior " +
                    "from territoire T " +
                    "where lower(nom) like(lower(@v_name))" +
                    ")" +
                    "union " +
                    "(" +
                    "select T.*, 2 prior " +
                    "from territoire T " +
                    "where lower(nom) like(lower(@v_name)%) " +
                    "order by length(nom) desc " +
                    ")" +
                    ") U " +
                    "order by U.prior " +
                    "limit 1";

                Request.Parameters.Add(DbUtil.CreateParameter(Request, "@v_name", DbType.String, nom));

                Reader = await Request.ExecuteReaderAsync();

                if (Reader.HasRows && Reader.Read())
                    _territoire = Map(Reader);

                Reader.Close();

                if (_territoire != null)
                    territoire = Create(_territoire, true, false);
            }
            catch (Exception)
            {
                if (Reader != null && !Reader.IsClosed)
                    Reader.Close();
            }

            return territoire;
        }

        public async Task<List<Territoire>> GetAllAsync(bool withCommunes = false)
        {
            var territoires = new List<Territoire>();
            var _territoires = new List<Dictionary<string, object>>();

            try
            {
                Request.CommandText = "select * " +
                    "from territoire " +
                    "order by nom desc";

                Reader = await Request.ExecuteReaderAsync();

                if (Reader.HasRows)
                    while (await Reader.ReadAsync())
                        _territoires.Add(Map(Reader));

                Reader.Close();

                foreach (var row in _territoires)
                    territoires.Add(Create(row, true, withCommunes));

            }
            catch (Exception)
            {
            }

            return territoires;
        }

        public List<Territoire> GetAll(Province province, bool withCommunes = false)
        {
            var territoires = new List<Territoire>();
            var _territoires = new List<Dictionary<string, object>>();

            try
            {
                Request.CommandText = "select * " +
                     "from territoire " +
                     "where province_id = @v_province_id " +
                     "order by nom desc";

                Request.Parameters.Add(DbUtil.CreateParameter(Request, "@v_province_id", DbType.Int32, province.Id));
                
                Reader = Request.ExecuteReader();

                if (Reader.HasRows)
                    while (Reader.Read())
                        _territoires.Add(Map(Reader));

                Reader.Close();

                foreach (var row in _territoires)
                {
                    var territoire = Create(row, true, withCommunes);
                    territoire.Province = province;
                    territoires.Add(territoire);
                }
            }
            catch (Exception)
            {
            }

            return territoires;
        }

        public async Task<List<Territoire>> GetAllAsync(Province province, bool withCommunes = false)
        {
            var territoires = new List<Territoire>();
            var _territoires = new List<Dictionary<string, object>>();

            try
            {
                Request.CommandText = "select * " +
                    "from territoire " +
                    "where province_id = @v_province_id " +
                    "order by nom desc";

                Request.Parameters.Add(DbUtil.CreateParameter(Request, "@v_province_id", DbType.Int32, province.Id));

                Reader = await Request.ExecuteReaderAsync();

                if (Reader.HasRows)
                    while (Reader.Read())
                        _territoires.Add(Map(Reader));

                Reader.Close();

                foreach (var row in _territoires)
                {
                    var territoire = Create(row, true, withCommunes);
                    territoire.Province = province;
                    territoires.Add(territoire);
                }
            }
            catch (Exception)
            {
            }

            return territoires;
        }

    }
}
