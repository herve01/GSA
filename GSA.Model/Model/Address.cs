using Newtonsoft.Json;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.Serialization;

namespace GSA.Model
{
    [DataContract(Name = "address")]
    public class Address : ModelBase, IDataErrorInfo
    {
        public bool IsRequired { get; set; }

        private string _number;
        [DataMember(Name = "number", IsRequired = false)]
        public string Numero
        {
            get { return _number; }
            set
            {
                if(_number != value)
                {
                    _number = value;
                    RaisePropertyChanged(() => Numero);
                    RaisePropertyChanged(() => String);
                }
            }
        }

        private string _street;
        [DataMember(Name = "avenue", IsRequired = false)]
        public string Avenue
        {
            get { return _street; }
            set
            {
                if (_street != value)
                {
                    _street = value;
                    RaisePropertyChanged(() => Avenue);
                    RaisePropertyChanged(() => String);
                }
            }
        }

        private Commune _commune;
        [DataMember(Name = "commune", IsRequired = false)]
        public Commune Commune
        {
            get { return _commune; }
            set
            {
                if (_commune != value)
                {
                    _commune = value;
                    RaisePropertyChanged(() => Commune);
                    RaisePropertyChanged(() => String);
                }
            }
        }

        private string _quartier;
        [DataMember(Name = "quartier", IsRequired = false)]
        public string Quartier
        {
            get { return _quartier; }
            set
            {
                if (_quartier != value)
                {
                    _quartier = value;
                    RaisePropertyChanged(() => Quartier);
                    RaisePropertyChanged(() => String);
                }
            }
        }

        public string Error
        {
            get
            {
                if (this["Avenue"] != string.Empty)
                    return this["Avenue"];
                else if (this["Numero"] != string.Empty)
                    return this["Numero"];
                else if (this["Quartier"] != string.Empty)
                    return this["Quartier"];
                else if (this["Commune"] != string.Empty)
                    return this["Commune"];

                return string.Empty;
            }
        }

        public string this[string columnName]
        {
            get
            {
                string error = string.Empty;

                if (!IsRequired)
                    return error;

                switch (columnName)
                {
                    case "Avenue":
                        if (string.IsNullOrWhiteSpace(Avenue))
                            error = "La rue ne peut être vide.";
                        break;

                    case "Numero":
                        if (string.IsNullOrWhiteSpace(Numero))
                            error = "Le numéro ne peut être vide.";
                        break;

                    case "Quartier":
                        if (string.IsNullOrWhiteSpace(Quartier))
                            error = "Le quartier ne peut être vide.";
                        break;

                    case "Commune":
                        if (Commune == null)
                            error = "La commune ne peut être vide.";
                        break;

                    default:
                        break;
                }

                return error;
            }
        }

        public override string ToString()
        {
            if (Numero == null && Avenue == null && Commune == null && Quartier == null)
                return null;
            
            return (Numero ?? string.Empty) + ", " + (Avenue ?? string.Empty) + (Quartier != null ? ", " + Quartier.ToString() : string.Empty)
                + (Commune != null ? ", " + Commune.ToString() : string.Empty);
        }

        public string String
        {
            get
            {
                return ToString();
            }
        }

        public override string ToJson()
        {
            var dic = new Dictionary<string, object>()
            {
                { "Numero", Numero },
                { "Avenue", Avenue },
                { "Quartier", Quartier },
                { "Commune", Commune?.ToJson() }
            };

            return JsonConvert.SerializeObject(dic);
        }

        public new static object FromJson(string strDic)
        {
            var dic = JsonConvert.DeserializeObject<Dictionary<string, object>>(strDic);

            var address = new Address()
            {
                Numero = dic["Numero"].ToString(),
                Avenue = dic["Avenue"].ToString(),
                Quartier = dic["Quartier"].ToString(),
            };

            if (dic["Commune"] != null)
                address.Commune = Commune.FromJson(dic["Commune"].ToString()) as Commune;

            return address;
        }
    }
}
