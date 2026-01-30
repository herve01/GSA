
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace GSA.Model
{
    [DataContract(Name = "continent")]
    public class Continent : ModelBase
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

        [DataMember(Name = "countries", IsRequired = false)]
        public List<Country> Countries { get; set; }

        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType())
            {
                return false;
            }

            var continent = obj as Continent;

            return continent != null && ((continent.Id > 0 && Id == continent.Id) ||
                continent.Name.ToLower() == Name.ToLower());
        }

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }
    }
}
