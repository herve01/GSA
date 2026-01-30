using GSA.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;

namespace GSA.Dao
{
    public class CommuneDao : Dao<Commune>
    {
        public CommuneDao(DbConnection connection = null) : base(connection)
        {
        }

        public override int Add(Commune secteur)
        {
            return 0;
        }

        public override int Update(Commune secteur, Commune old)
        {
            return Add(secteur);
        }

        public override int Delete(Commune obj)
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
                { "territoire_id", row["territoire_id"] }
            };
        }
        
        private Commune Create(Dictionary<string, object> row, bool withZone)
        {
            var secteur = new Commune()
            {
                Id = int.Parse(row["id"].ToString()),
                Nom = row["nom"].ToString(),
                Type = DbUtil.ToCommuneType(row["type"].ToString())
            };

            if (withZone)
                secteur.Zone = new TerritoireDao(Connection).Get(int.Parse(row["territoire_id"].ToString()));
            
            return secteur;
        }

        public async Task<string> GetMapAsync(Commune commune)
        {
            try
            {
                Request.CommandText = "select map " +
                    "from commune " +
                    "where id = @v_id";

                Request.Parameters.Add(DbUtil.CreateParameter(Request, "@v_id", DbType.Int32, commune.Id));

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

        public Commune Get(int id)
        {
            Commune secteur = null;
            Dictionary<string, object> _secteur = null;

            try
            {
                Request.CommandText = "select * " +
                    "from secteur " +
                    "where id = @v_id";
                
                Request.Parameters.Add(DbUtil.CreateParameter(Request, "@v_id", DbType.Int32, id));

                Reader = Request.ExecuteReader();

                if (Reader.HasRows && Reader.Read())
                    _secteur = Map(Reader);

                Reader.Close();

                if (_secteur != null)
                    secteur = Create(_secteur, true);
            }
            catch (Exception)
            {
            }

            return secteur;
        }

        public async Task<Commune> GetAsync(int id)
        {
            Commune secteur = null;
            Dictionary<string, object> _secteur = null;

            try
            {
                Request.CommandText = "select * " +
                    "from secteur " +
                    "where id = @v_id";

                Request.Parameters.Add(DbUtil.CreateParameter(Request, "@v_id", DbType.Int32, id));

                Reader = await Request.ExecuteReaderAsync();

                if (Reader.HasRows && Reader.Read())
                    _secteur = Map(Reader);

                Reader.Close();

                if (_secteur != null)
                    secteur = Create(_secteur, true);
            }
            catch (Exception)
            {
            }

            return secteur;
        }

        public async Task<List<Commune>> GetAllAsync()
        {
            var secteurs = new List<Commune>();
            var _secteurs = new List<Dictionary<string, object>>();

            try
            {
                Request.CommandText = "select * " +
                    "from secteur " +
                    "order by nom desc";

                Reader = await Request.ExecuteReaderAsync();

                if (Reader.HasRows)
                    while (await Reader.ReadAsync())
                        _secteurs.Add(Map(Reader));

                Reader.Close();

                foreach (var row in _secteurs)
                    secteurs.Add(Create(row, true));

            }
            catch (Exception)
            {
            }

            return secteurs;
        }

        public List<Commune> GetAll(Territoire territoire)
        {
            var secteurs = new List<Commune>();
            var _secteurs = new List<Dictionary<string, object>>();

            try
            {
                Request.CommandText = "select * " +
                    "from secteur " +
                    "where territoire_id = @v_territoire_id " +
                    "order by nom desc";

                Request.Parameters.Add(DbUtil.CreateParameter(Request, "@v_territoire_id", DbType.Int32, territoire.Id));

                Reader = Request.ExecuteReader();

                if (Reader.HasRows)
                    while (Reader.Read())
                        _secteurs.Add(Map(Reader));

                Reader.Close();

                foreach (var row in _secteurs)
                {
                    var secteur = Create(row, false);
                    secteur.Zone = territoire;
                    secteurs.Add(secteur);
                }
            }
            catch (Exception)
            {
            }

            return secteurs;
        }

        public async Task<List<Commune>> GetAllAsync(Territoire territoire)
        {
            var secteurs = new List<Commune>();
            var _secteurs = new List<Dictionary<string, object>>();

            try
            {
                Request.CommandText = "select * " +
                    "from secteur " +
                    "where territoire_id = @v_territoire_id " +
                    "order by nom desc";

                Request.Parameters.Add(DbUtil.CreateParameter(Request, "@v_territoire_id", DbType.Int32, territoire.Id));

                Reader = await Request.ExecuteReaderAsync();

                if (Reader.HasRows)
                    while (Reader.Read())
                        _secteurs.Add(Map(Reader));

                Reader.Close();

                foreach (var row in _secteurs)
                {
                    var secteur = Create(row, false);
                    secteur.Zone = territoire;
                    secteurs.Add(secteur);
                }
            }
            catch (Exception)
            {
            }

            return secteurs;
        }

    }
}
