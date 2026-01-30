using GSA.Model;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Threading.Tasks;

namespace GSA.Dao
{
    public class CountryDao : Dao<Country>
    {
        public CountryDao(DbConnection connection = null) : base(connection)
        {
        }

        public override int Add(Country country)
        {
            try
            {
                Request.CommandText = "insert into country(id, french_name, english_name, surface, continent_id) " +
                    "values(@v_code, @v_name, @v_english_name, @v_surface, @v_continent_id)";

                Request.Parameters.Add(DbUtil.CreateParameter(Request, "@v_code", System.Data.DbType.StringFixedLength, country.Id));
                Request.Parameters.Add(DbUtil.CreateParameter(Request, "@v_name", System.Data.DbType.String, country.FrenchName));
                Request.Parameters.Add(DbUtil.CreateParameter(Request, "@v_english_name", System.Data.DbType.String, country.EnglishName));
                Request.Parameters.Add(DbUtil.CreateParameter(Request, "@v_surface", System.Data.DbType.Single, country.Surface));
                Request.Parameters.Add(DbUtil.CreateParameter(Request, "@v_continent_id", System.Data.DbType.Int32, country.Continent.Id));

                return Request.ExecuteNonQuery();
            }
            catch (Exception)
            {
                return -1;
            }
        }

        public override int Delete(Country country)
        {
            try
            {
                Request.CommandText = "delete from country " +
                    "where id = @v_code";

                Request.Parameters.Add(DbUtil.CreateParameter(Request, "@v_code", System.Data.DbType.StringFixedLength, country.Id));
                
                return Request.ExecuteNonQuery();
            }
            catch (Exception)
            {
                return -1;
            }
        }

        public override int Update(Country country, Country old)
        {
            try
            {
                Request.CommandText = "update country " +
                    "set id = @v_code, " +
                    "french_name = @v_name, " +
                    "surface = @v_surface, " +
                    "english_name = @v_english_name, " +
                    "continent_id = @v_continent_id " +
                    "where id = @v_id";

                Request.Parameters.Add(DbUtil.CreateParameter(Request, "@v_code", System.Data.DbType.StringFixedLength, country.Id));
                Request.Parameters.Add(DbUtil.CreateParameter(Request, "@v_name", System.Data.DbType.String, country.FrenchName));
                Request.Parameters.Add(DbUtil.CreateParameter(Request, "@v_surface", System.Data.DbType.Single, country.Surface));
                Request.Parameters.Add(DbUtil.CreateParameter(Request, "@v_english_name", System.Data.DbType.String, country.EnglishName));
                Request.Parameters.Add(DbUtil.CreateParameter(Request, "@v_continent_id", System.Data.DbType.Int32, country.Continent.Id));
                Request.Parameters.Add(DbUtil.CreateParameter(Request, "@v_id", System.Data.DbType.StringFixedLength, old.Id));

                return Request.ExecuteNonQuery();
            }
            catch (Exception)
            {
                return -1;
            }
        }

        protected override Dictionary<string, object> Map(DbDataReader row)
        {
            return new Dictionary<string, object>()
            {
                { "id", row["id"] },
                { "french_name", row["french_name"] },
                { "surface", row["surface"] },
                { "english_name", row["english_name"] },
                { "svg_map", row["svg_map"] },
                { "continent_id", row["continent_id"] }
            };
        }

        private Country Create(Dictionary<string, object> row, bool withContinent, bool withCities)
        {
            var country = new Country()
            {
                Id = row["id"].ToString(),
                FrenchName = row["french_name"].ToString(),
                EnglishName = row["english_name"].ToString(),
                Surface = float.Parse(row["surface"].ToString()),
                //SVGMap = row["svg_map"].ToString()
            };

            if (withContinent)
                country.Continent = new ContinentDao(Connection).Get(int.Parse(row["continent_id"].ToString()));

            if (withCities)
                country.Cities = new CityDao(Connection).GetAll(country);

            return country;
        }

        public Country Get(string code)
        {
            Country country = null;
            Dictionary<string, object> _country = null;

            try
            {
                Request.CommandText = "select * " +
                    "from country " +
                    "where id = @v_code";

                Request.Parameters.Add(DbUtil.CreateParameter(Request, "@v_code", System.Data.DbType.StringFixedLength, code));

                Reader = Request.ExecuteReader();

                if (Reader != null && Reader.HasRows && Reader.Read())
                    _country = Map(Reader);

                Reader.Close();

                if (_country != null)
                    country = Create(_country, true, false);
            }
            catch (Exception)
            {
            }

            return country;
        }

        public async Task<Country> GetAsync(string code)
        {
            Country country = null;
            Dictionary<string, object> _country = null;

            try
            {
                Request.CommandText = "select * " +
                    "from country " +
                    "where id = @v_code";

                Request.Parameters.Add(DbUtil.CreateParameter(Request, "@v_code", System.Data.DbType.StringFixedLength, code));

                Reader = await Request.ExecuteReaderAsync();

                if (Reader != null && Reader.HasRows && Reader.Read())
                    _country = Map(Reader);

                Reader.Close();

                if (_country != null)
                    country = Create(_country, true, false);
            }
            catch (Exception)
            {
            }

            return country;
        }

        public async Task<List<Country>> GetAllAsync(bool withCities = false)
        {
            var countries = new List<Country>();
            var _countries = new List<Dictionary<string, object>>();

            try
            {
                Request.CommandText = "select * " +
                    "from country " +
                    "order by french_name";

                Reader = await Request.ExecuteReaderAsync();

                if (Reader != null && Reader.HasRows)
                {
                    while (Reader.Read())
                        _countries.Add(Map(Reader));
                }

                Reader.Close();

                foreach (var row in _countries)
                    countries.Add(Create(row, true, withCities));
            }
            catch (Exception)
            {
                if (Reader != null)
                    Reader.Close();
            }

            return countries;
        }
        
        public List<Country> GetAll(Continent continent)
        {
            var countries = new List<Country>();
            var _countries = new List<Dictionary<string, object>>();

            try
            {
                Request.CommandText = "select * " +
                    "from country " +
                    "where continent_id = @v_continent_id " +
                    "order by french_name";

                Request.Parameters.Add(DbUtil.CreateParameter(Request, "@v_continent_id", System.Data.DbType.Int32, continent.Id));

                Reader = Request.ExecuteReader();

                if (Reader != null && Reader.HasRows)
                {
                    while (Reader.Read())
                        _countries.Add(Map(Reader));
                }

                Reader.Close();

                foreach (var row in _countries)
                {
                    var country = Create(row, false, false);
                    country.Continent = continent;
                    countries.Add(country);
                }
            }
            catch (Exception)
            {
                if (Reader != null)
                    Reader.Close();
            }

            return countries;
        }

        public async Task<List<Country>> GetAllAsync(Continent continent)
        {
            var countries = new List<Country>();
            var _countries = new List<Dictionary<string, object>>();

            try
            {
                Request.CommandText = "select * " +
                    "from country " +
                    "where continent_id = @v_continent_id " +
                    "order by french_name";

                Request.Parameters.Add(DbUtil.CreateParameter(Request, "@v_continent_id", System.Data.DbType.Int32, continent.Id));

                Reader = await Request.ExecuteReaderAsync();

                if (Reader != null && Reader.HasRows)
                {
                    while (Reader.Read())
                        _countries.Add(Map(Reader));
                }

                Reader.Close();

                foreach (var row in _countries)
                {
                    var country = Create(row, false, false);
                    country.Continent = continent;
                    countries.Add(country);
                }
            }
            catch (Exception)
            {
                if (Reader != null)
                    Reader.Close();
            }

            return countries;
        }
    }
}
