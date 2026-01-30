using Newtonsoft.Json;
using GSA.Extension;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace GSA.Model
{
    [DataContract(Name = "commune")]
    public class Commune : ModelBase, ICloneable
    {
        [DataMember(Name = "id", IsRequired = false)]
        public new int Id { get; set; }
        
        private TypeCommune _type;
        [DataMember(Name = "type", IsRequired = false)]
        public TypeCommune Type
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
        
        private Territoire _zone;
        [DataMember(Name = "zone", IsRequired = false)]
        public Territoire Zone
        {
            get
            {
                return _zone;
            }
            set
            {
                if (value != _zone)
                {
                    _zone = value;
                    RaisePropertyChanged(() => Zone);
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
        
        public override string ToString()
        {
            return Type + " de " + Nom;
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

            var commune = (Commune)obj;

            return (commune.Id > 0 && commune.Id == Id);// || (Nom.ToLower().NoAccent() == commune.Nom.ToLower().NoAccent() && Type == commune.Type && Zone.Equals(commune.Zone));
        }

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

        public static TypeCommune ToType(string type)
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

        public override string ToJson()
        {
            var dic = new Dictionary<string, object>()
            {
                { "Id", Id },
                { "Nom", Nom },
                { "Type", Type.ToString() },
                { "Zone", Zone?.ToJson() }
            };

            return JsonConvert.SerializeObject(dic);
        }

        public new static object FromJson(string strDic)
        {
            var dic = JsonConvert.DeserializeObject<Dictionary<string, object>>(strDic);

            var instance = new Commune()
            {
                Id = Convert.ToInt32(dic["Id"]),
                Nom = dic["Nom"].ToString(),
                Type = ToType(dic["Type"].ToString())
            };

            if (dic["Zone"] != null)
                instance.Zone = Territoire.FromJson(dic["Zone"].ToString()) as Territoire;

            return dic;
        }
    }

    public enum TypeCommune
    {
        Commune,
        Secteur,
        Chefferie
    }
}
