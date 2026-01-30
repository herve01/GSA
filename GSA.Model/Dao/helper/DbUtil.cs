using GSA.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using GSA.Model.Admin;
using System.Globalization;

namespace GSA.Dao
{
    public class DbUtil
    {
        public enum Entity
        {
            Inscription,
            Option,
            Ecole,
            Famille,
            Catégorie,
            Année,
            Classe,
            Province,
            Ville,
            Etablissement,
            Appel,
            Section,
            Domaine,
            Cours,
            Cote,
            Attribution,
            PaiementFS,
            AutreFrais,
            Extrait,
            Banque,
            Compte,
            Journal,
            Déclaration_Paiement,
            Evolution_Déclaration,
            Volume_Déclaration,
            Balance,
            Taux_Echange,
            Devise,
            Pénalité,
            Redressement,
            Utilisateur,
            Rôle,
            Application

        }

        public static bool IsConnectionActive()
        {
            using (var connection = DbProviderFactories.GetFactory(DbConfig.Providers[DbConfig.DbInvariant]).CreateConnection())
            {
                var connectionString = string.Format("server={0};user={1};password={2};database={3};port={4}",
                    DbConfig.ServerName,
                    DbConfig.DbUser,
                    DbConfig.DbPassword,
                    DbConfig.DbUser,
                    DbConfig.DbPassword);

                connection.ConnectionString = connectionString;

                try
                {
                    connection.Open();
                    return true;
                }
                catch (Exception)
                {
                    return false;
                }
            }
        }

        public static DbParameter CreateParameter(DbCommand cmd, string paramName, DbType type, object value, ParameterDirection direction = ParameterDirection.Input)
        {
            var param = cmd.CreateParameter();
            param.ParameterName = paramName;
            param.DbType = type;
            param.Value = value;
            param.Direction = direction;

            return param;
        }

        public static UserState ToUserState(string state)
        {
            switch (state)
            {
                case "Bloqué":
                    return UserState.Bloqué;

                case "Fonctionnel":
                    return UserState.Fonctionnel;

                default:
                    return UserState.Fonctionnel;
            }
        }

        public static UserType ToUserType(string type)
        {
            switch (type)
            {
                case "ADMIN":
                    return UserType.ADMIN;

                case "USER":
                    return UserType.USER;

                default:
                    return UserType.USER;
            }
        }

        public static TypeCommune ToCommuneType(string type)
        {
            switch (type)
            {
                case "Commune":
                    return TypeCommune.Commune;

                case "Chefferie":
                case "Chefférie":
                    return TypeCommune.Chefferie;

                case "Secteur":
                    return TypeCommune.Secteur;

                default:
                    return TypeCommune.Commune;
            }
        }

        public static TypeEtablissement ToEtablissementType(string type)
        {
            switch (type)
            {
                case "Ecole":
                    return TypeEtablissement.Ecole;

                case "Lycée":
                    return TypeEtablissement.Lycée;

                case "Institut":
                    return TypeEtablissement.Institut;

                case "Groupe":
                    return TypeEtablissement.Groupe;

                case "Collège":
                    return TypeEtablissement.Collège;

                case "Complexe":
                    return TypeEtablissement.Complexe;
                default:
                    return TypeEtablissement.Ecole;
            }
        }
        
        public static TypeTerritoire ToZoneType(string type)
        {
            switch (type)
            {
                case "Ville":
                    return TypeTerritoire.Ville;

                case "Territoire":
                    return TypeTerritoire.Territoire;
                    
                default:
                    return TypeTerritoire.Ville;
            }
        }

        public static Sex ToSex(string sex)
        {
            switch (sex)
            {
                case "Masculin":
                case "M":
                case "Homme":
                    return Sex.Masculin;
                case "Féminin":
                case "F":
                case "Femme":
                    return Sex.Féminin;

                default:
                    return Sex.Masculin;
            }
        }

        public static Jour ToJour(string jour)
        {
            switch (jour)
            {
                case "Lundi":
                    return Jour.Lundi;

                case "Mardi":
                    return Jour.Mardi;

                case "Mercredi":
                    return Jour.Mercredi;

                case "Jeudi":
                    return Jour.Jeudi;

                case "Vendredi":
                    return Jour.Vendredi;
                default:
                    return Jour.Samedi;

            }
        }

        public static DataTable DicToTable(List<Dictionary<string, object>> list)
        {
            DataTable result = new DataTable();
            if (list.Count == 0)
                return result;

            foreach (var entry in list[0])
            {
                var type = entry.Value.GetType();
                result.Columns.Add(new DataColumn(entry.Key, type));
            }
                

            foreach (var dic in list)
            {
                var row = new object[dic.Count];

                int k = 0;
                foreach (var entry in dic)
                    row[k++] = entry.Value is DBNull ? null : entry.Value;

                result.Rows.Add(row);
            }

            //result.Columns.AddRange(
            //    list[0].(r => new DataColumn(r.Key)).ToArray()
            //);

            //list.ForEach(r => result.Rows.Add(r.Select(c => c.Value).Cast<object>().ToArray()));

            return result;
        }

        public static DataTable DicToTable(List<Dictionary<string, object>> data, List<Type> types)
        {
            DataTable result = new DataTable();

            if (data.Count == 0)
                return result;

            int i = 0;
            foreach (var entry in data[0])
            {
                var type = types[i];
                result.Columns.Add(new DataColumn(entry.Key, type));

                i++;
            }

            foreach (var dic in data)
            {
                var row = new object[dic.Count];

                int k = 0;
                foreach (var entry in dic)
                    row[k++] = entry.Value is DBNull ? null : entry.Value;

                result.Rows.Add(row);
            }

            //result.Columns.AddRange(
            //    list[0].(r => new DataColumn(r.Key)).ToArray()
            //);

            //list.ForEach(r => result.Rows.Add(r.Select(c => c.Value).Cast<object>().ToArray()));

            return result;
        }

        public static DataTable DicToTable(List<Dictionary<string, object>> data, List<string> columns, List<Type> types)
        {
            DataTable result = new DataTable();

            int i = 0;
            foreach (var column in columns)
            {
                var type = types[i];
                result.Columns.Add(new DataColumn(column, type));

                i++;
            }

            foreach (var dic in data)
            {
                var row = new object[dic.Count];

                int k = 0;
                foreach (var entry in dic)
                    row[k++] = entry.Value is DBNull ? null : entry.Value;

                result.Rows.Add(row);
            }

            //result.Columns.AddRange(
            //    list[0].(r => new DataColumn(r.Key)).ToArray()
            //);

            //list.ForEach(r => result.Rows.Add(r.Select(c => c.Value).Cast<object>().ToArray()));

            return result;
        }

        public static DataTable ConformColumnsTypes(DataTable table, List<Type> types)
        {

            DataTable result = new DataTable();
            try
            {
                int i = 0;
                foreach (DataColumn column in table.Columns)
                {
                    var type = types[i];
                    result.Columns.Add(new DataColumn(column.ColumnName, type));

                    i++;
                }

                foreach (DataRow row in table.Rows)
                {
                    var row_ = new object[types.Count];
                    int k = 0;
                    foreach (DataColumn column in table.Columns)
                    {
                        var type_ = types[k];
                        if (row[k] is DBNull)
                            row_[k] = row[column.ColumnName];
                        else
                        {
                            var value = row[column.ColumnName];
                            if (value == null)
                            {
                                row_[k] = null;
                            }
                            else if (type_.Equals(typeof(DateTime)))
                            {
                                if (DateTime.TryParseExact(value.ToString(), "MM/dd/yyyy hh:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime out_))
                                    row_[k] = out_;
                                else
                                    row_[k] = value;
                            }
                            else
                            {
                                if (value.GetType() == type_)
                                    row_[k] = value;
                                else
                                {
                                    if (type_.Equals(typeof(int)) || type_.Equals(typeof(float)) || type_.Equals(typeof(double)) || type_.Equals(typeof(decimal)))
                                    {
                                        var v_ = value.ToString();
                                        v_ = v_.Replace('.', ',');
                                        if (type_.Equals(typeof(int)))
                                            row_[k] = int.Parse(v_);
                                        else if (type_.Equals(typeof(float)))
                                            row_[k] = float.Parse(v_);
                                        else if (type_.Equals(typeof(double)))
                                            row_[k] = double.Parse(v_);
                                        else 
                                            row_[k] = decimal.Parse(v_);
                                    }
                                    else
                                    {
                                        var convertedValue = types[k].Equals(typeof(byte[])) ? value is string ? Convert.FromBase64String(value.ToString()) : value : Convert.ChangeType(value, types[k]);
                                        row_[k] = convertedValue;
                                    }
                                    
                                }
                                
                            }

                        }
                        // row_[k] = row[column.ColumnName] is DBNull ? row[column.ColumnName] : Convert.ChangeType(row[column.ColumnName], types[k]);
                        k++;
                    }


                    result.Rows.Add(row_);
                }
            }
            catch (Exception)
            {
            }
            

            return result;
        }
        public static string DateToEnglishDateFormat(DateTime date)
        {
            return date.Year + "-" + date.Month + "-" + date.Day;
        }

        public static string DateToEnglishTimeFormat(DateTime date)
        {
            return date.Year + "-" + date.Month + "-" + date.Day + " " + date.Hour + ":" + date.Minute + ":" + date.Second;
        }
    }
}
