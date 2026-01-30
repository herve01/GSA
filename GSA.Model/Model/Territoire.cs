using Newtonsoft.Json;
using GSA.Extension;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

namespace GSA.Model
{
    [DataContract(Name = "territoire")]
    public class Territoire : ModelBase, ICloneable
    {
        public Territoire()
        {
            Communes = new List<Commune>();
        }

        [DataMember(Name = "id", IsRequired = false)]
        public new int Id { get; set; }
        
        private List<Commune> _communes;
        [DataMember(Name = "communes", IsRequired = false)]
        public List<Commune> Communes
        {
            get
            {
                return _communes;
            }
            set
            {
                if (value != _communes)
                {
                    _communes = value;
                    RaisePropertyChanged(() => Communes);
                    RaisePropertyChanged(() => NbreCommunes);
                    RaisePropertyChanged(() => NbreSecteurs);
                    RaisePropertyChanged(() => NbreChefferies);
                }

            }
        }
        
        private TypeTerritoire _type;
        [DataMember(Name = "type", IsRequired = false)]
        public TypeTerritoire Type
        {
            get
            {
                return _type;
            }
            set
            {
                if (value != _type)
                {
                    _type = value;
                    RaisePropertyChanged(() => Type);
                }

            }
        }
        
        private Province _province;
        [DataMember(Name = "province", IsRequired = false)]
        public Province Province
        {
            get
            {
                return _province;
            }
            set
            {
                if (value != _province)
                {
                    _province = value;
                    RaisePropertyChanged(() => Province);
                }

            }
        }

        private string _nom;
        [DataMember(Name = "nom", IsRequired = false)]
        public string Nom
        {
            get
            {
                return _nom;
            }
            set
            {
                if (value != _nom)
                {
                    _nom = value;
                    RaisePropertyChanged(() => Nom);
                }

            }
        }

        [JsonIgnore]
        public int NbreCommunes
        {
            get
            {
                return Communes.Count(c => c.Type == TypeCommune.Commune);
            }
        }

        [JsonIgnore]
        public int NbreSecteurs
        {
            get
            {
                return Communes.Count(c => c.Type == TypeCommune.Secteur);
            }
        }

        [JsonIgnore]
        public int NbreChefferies
        {
            get
            {
                return Communes.Count(c => c.Type == TypeCommune.Chefferie);
            }
        }
        
        public override string ToString()
        {
            return Nom;
        }
        
        public object Clone()
        {
            return MemberwiseClone();
        }

        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType())
            {
                return false;
            }

            var zone = (Territoire)obj;

            return (zone.Id > 0 && zone.Id == Id) || (Nom.ToLower().NoAccent() == zone.Nom.ToLower().NoAccent() && zone.Type == Type && Province.Equals(zone.Province));
        }

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

        public static TypeTerritoire ToType(string type)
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

        public override string ToJson()
        {
            var dic = new Dictionary<string, object>()
            {
                { "Id", Id },
                { "Nom", Nom },
                { "Type", Type.ToString() },
                { "Province", Province?.ToJson() }
            };

            return JsonConvert.SerializeObject(dic);
        }

        public new static object FromJson(string strDic)
        {
            var dic = JsonConvert.DeserializeObject<Dictionary<string, object>>(strDic);

            var zone = new Territoire()
            {
                Id = Convert.ToInt32(dic["Id"]),
                Nom = dic["Nom"].ToString(),
                Type = ToType(dic["Type"].ToString())
            };

            if (dic["Province"] != null)
                zone.Province = Province.FromJson(dic["Province"].ToString()) as Province;

            return dic;
        }
    }

    public enum TypeTerritoire
    {
        Ville,
        Territoire
    }
}
