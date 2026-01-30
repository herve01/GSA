
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace GSA.Model
{
    [DataContract(Name = "country")]
    public class Country : ModelBase
    {
        public Country()
        {
            Cities = new List<City>();
        }

        private string _frenchName;
        [DataMember(Name = "frenchName", IsRequired = false)]
        public string FrenchName
        {
            get
            {
                return _frenchName;
            }
            set
            {
                if (value != _frenchName)
                {
                    _frenchName = value;
                    RaisePropertyChanged(() => FrenchName);
                }
            }
        }

        private string _englishName;
        [DataMember(Name = "englishName", IsRequired = false)]
        public string EnglishName
        {
            get
            {
                return _englishName;
            }
            set
            {
                if (value != _englishName)
                {
                    _englishName = value;
                    RaisePropertyChanged(() => EnglishName);
                }
            }
        }

        private string _code2;
        [DataMember(Name = "code2", IsRequired = false)]
        public string Code2
        {
            get
            {
                return _code2;
            }
            set
            {
                if (value != _code2)
                {
                    _code2 = value;
                    RaisePropertyChanged(() => Code2);
                }
            }
        }

        private double _surface;
        [DataMember(Name = "surface", IsRequired = false)]
        public double Surface
        {
            get
            {
                return _surface;
            }
            set
            {
                if (value != _surface)
                {
                    _surface = value;
                    RaisePropertyChanged(() => Code2);
                }
            }
        }

        private string _svgMap;
        [DataMember(Name = "svgMap", IsRequired = false)]
        public string SVGMap
        {
            get
            {
                return _svgMap;
            }
            set
            {
                if (value != _svgMap)
                {
                    _svgMap = value;
                    RaisePropertyChanged(() => SVGMap);
                }
            }
        }

        private Continent _continent;
        [DataMember(Name = "continent", IsRequired = false)]
        public Continent Continent
        {
            get
            {
                return _continent;
            }
            set
            {
                if (value != _continent)
                {
                    _continent = value;
                    RaisePropertyChanged(() => Continent);
                }
            }
        }

        [DataMember(Name = "cities", IsRequired = false)]
        public List<City> Cities { get; set; }

        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType())
            {
                return false;
            }

            var country = obj as Country;

            return country != null && ((!string.IsNullOrWhiteSpace(country.Id) && Id == country.Id));
        }

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }
    }
}
