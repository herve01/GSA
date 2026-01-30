using Newtonsoft.Json;
using GSA.Extension;
using GSA.Model.Inscription;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

namespace GSA.Model
{
    [DataContract(Name = "province")]
    public class Province : ModelBase, ICloneable
    {
        public Province()
        {
            Zones = new List<Territoire>();
            Communes = new List<Commune>();
        }

        [DataMember(Name = "id", IsRequired = false)]
        public new int Id { get; set; }

        private List<Territoire> _zones;
        [DataMember(Name = "zones", IsRequired = false)]
        public List<Territoire> Zones
        {
            get { return _zones; }
            set
            {
                if (_zones != value)
                {
                    _zones = value;
                    RaisePropertyChanged(() => Zones);
                    RaisePropertyChanged(() => NbreVilles);
                    RaisePropertyChanged(() => NbreTerritoires);
                }
            }
        }

        private List<Commune> _communes;
        [DataMember(Name = "communes", IsRequired = false)]
        public List<Commune> Communes
        {
            get { return _communes; }
            set
            {
                if (_communes != value)
                {
                    _communes = value;
                    RaisePropertyChanged(() => Communes);
                    RaisePropertyChanged(() => NbreCommunes);
                    RaisePropertyChanged(() => NbreSecteurs);
                    RaisePropertyChanged(() => NbreChefferies);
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

        private double _superficie;
        [DataMember(Name = "superficie", IsRequired = false)]
        public double Superficie
        {
            get
            {
                return _superficie;
            }
            set
            {
                if (value != _superficie)
                {
                    _superficie = value;
                    RaisePropertyChanged(() => Superficie);
                }

            }
        }

        private string _geoTrace;
        [DataMember(Name = "geoTrace", IsRequired = false)]
        public string Map
        {
            get
            {
                return _geoTrace;
            }
            set
            {
                if (value != _geoTrace)
                {
                    _geoTrace = value;
                    RaisePropertyChanged(() => Map);
                }

            }
        }
        
        public int NbreVilles
        {
            get
            {
                return Zones.Count(z => z.Type == TypeTerritoire.Ville);
            }
        }

        public int NbreTerritoires
        {
            get
            {
                return Zones.Count(z => z.Type == TypeTerritoire.Territoire);
            }
        }

        public int NbreCommunes
        {
            get
            {
                return Communes.Count(c => c.Type == TypeCommune.Commune);
            }
        }

        public int NbreSecteurs
        {
            get
            {
                return Communes.Count(c => c.Type == TypeCommune.Secteur);
            }
        }

        public int NbreChefferies
        {
            get
            {
                return Communes.Count(c => c.Type == TypeCommune.Chefferie);
            }
        }
        
        public override string ToString()
        {
            return "Province de " + Nom;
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

            var prov = (Province)obj;

            return (prov.Id > 0 && prov.Id == Id); // || (Nom.ToLower().NoAccent() == prov.Nom.ToLower().NoAccent());
        }
        
        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

        public override string ToJson()
        {
            var dic = new Dictionary<string, object>()
            {
                { "Id", Id },
                { "Nom", Nom }
            };

            return JsonConvert.SerializeObject(dic);
        }

        public new static object FromJson(string strDic)
        {
            var dic = JsonConvert.DeserializeObject<Dictionary<string, object>>(strDic);

            return new Province()
            {
                Id = Convert.ToInt32(dic["Id"]),
                Nom = dic["Nom"].ToString()
            };
        }
    }
}
