using GSA.Model;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Threading.Tasks;

namespace GSA.Dao
{
    public class ContinentDao : Dao<Continent>
    {
        public ContinentDao(DbConnection connection = null) : base(connection)
        {

        }

        public override int Add(Continent continent)
        {
            return 0;
        }

        public override int Delete(Continent continent)
        {
            return 0;
        }

        public override int Update(Continent continent, Continent old = null)
        {
            return 0;
        }

        protected override Dictionary<string, object> Map(DbDataReader row)
        {
            return new Dictionary<string, object>()
            {
                { "id", row["id"] },
                { "name", row["name"] },
            };
        }

        private Continent Create(Dictionary<string, object> row, bool withCountries)
        {
            var continent = new Continent()
            {
                Id = int.Parse(row["id"].ToString()),
                Name = row["name"].ToString()
            };

            if (withCountries)
                continent.Countries = new CountryDao(Connection).GetAll(continent);

            return continent;
        }

        public Continent Get(int id)
        {
            Continent continent = null;
            Dictionary<string, object> _continent = null;

            try
            {
                Request.CommandText = "select * " +
                    "from continent " +
                    "where id = @v_id";

                Request.Parameters.Add(DbUtil.CreateParameter(Request, "@v_id", System.Data.DbType.Int32, id));

                Reader = Request.ExecuteReader();

                if (Reader != null && Reader.HasRows && Reader.Read())
                    _continent = Map(Reader);

                Reader.Close();

                if (_continent != null)
                    continent = Create(_continent, false);
            }
            catch (Exception)
            {
                if (Reader != null)
                    Reader.Close();
            }

            return continent;
        }

        public async Task<Continent> GetAsync(int id)
        {
            Continent continent = null;
            Dictionary<string, object> _continent = null;

            try
            {
                Request.CommandText = "select * " +
                    "from continent " +
                    "where id = @v_id";

                Request.Parameters.Add(DbUtil.CreateParameter(Request, "@v_id", System.Data.DbType.Int32, id));

                Reader = await Request.ExecuteReaderAsync();

                if (Reader != null && Reader.HasRows && Reader.Read())
                    _continent = Map(Reader);

                Reader.Close();

                if (_continent != null)
                    continent = Create(_continent, false);
            }
            catch (Exception)
            {
                if (Reader != null)
                    Reader.Close();
            }

            return continent;
        }

        public async Task<List<Continent>> GetAllAsync(bool withCountries = false)
        {
            var continents = new List<Continent>();
            var _continents = new List<Dictionary<string, object>>();

            try
            {
                Request.CommandText = "select * " +
                    "from continent " +
                    "order by name";

                Reader = await Request.ExecuteReaderAsync();

                if (Reader != null && Reader.HasRows)
                {
                    while (Reader.Read())
                        _continents.Add(Map(Reader));
                }

                Reader.Close();

                foreach (var row in _continents)
                    continents.Add(Create(row, withCountries));
            }
            catch (Exception)
            {
                if (Reader != null)
                    Reader.Close();
            }

            return continents;
        }
    }
}
