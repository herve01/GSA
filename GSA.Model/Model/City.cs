
using System.Runtime.Serialization;

namespace GSA.Model
{
    [DataContract(Name = "city")]
    public class City : ModelBase
    {
        [DataMember(Name = "id", IsRequired = false)]
        public new int Id { get; set; }

        private string _name;
        [DataMember(Name = "name", IsRequired = false)]
        public string Name
        {
            get
            {
                return _name;
            }
            set
            {
                if (value != _name)
                {
                    _name = value;
                    RaisePropertyChanged(() => Name);
                }
            }
        }

        private string _district;
        [DataMember(Name = "district", IsRequired = false)]
        public string District
        {
            get
            {
                return _district;
            }
            set
            {
                if (value != _district)
                {
                    _district = value;
                    RaisePropertyChanged(() => District);
                }
            }
        }

        private Country _country;
        [DataMember(Name = "country", IsRequired = false)]
        public Country Country
        {
            get
            {
                return _country;
            }
            set
            {
                if (value != _country)
                {
                    _country = value;
                    RaisePropertyChanged(() => Country);
                }
            }
        }

        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType())
            {
                return false;
            }

            var city = obj as City;

            return city != null && ((city.Id > 0 && Id == city.Id) ||
                (city.Name.ToLower() == Name.ToLower() && city.Country.Equals(Country) && city.District.ToLower() == District.ToLower()));
        }

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

        public override string ToString()
        {
            return Name;
        }
    }
}
