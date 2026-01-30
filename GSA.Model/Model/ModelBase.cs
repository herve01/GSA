using System;
using System.ComponentModel;
using System.Linq.Expressions;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace GSA.Model
{
    [DataContract]
    public class ModelBase : INotifyPropertyChanged
    {
        protected bool _isEnabled;
        protected bool _isSelected;
        protected string _id;
        protected string _externalError;
        protected object _dependant;
        protected DateTime _createdAt;
        protected DateTime _updatedAt;
        [JsonIgnore]
        public virtual bool IsSelected
        {
            get
            {
                return _isSelected;
            }
            set
            {
                if (_isSelected != value)
                {
                    _isSelected = value;
                    RaisePropertyChanged(() => IsSelected);
                }
            }
        }
        [JsonIgnore]
        public virtual bool IsEnabled
        {
            get
            {
                return _isEnabled;
            }
            set
            {
                if (_isEnabled != value)
                {
                    _isEnabled = value;
                    RaisePropertyChanged(() => IsEnabled);
                }
            }
        }

        [DataMember(Name = "id", IsRequired = false)]
        public string Id
        {
            get
            {
                return _id;
            }
            set
            {
                if (_id != value)
                {
                    _id = value;
                    RaisePropertyChanged(() => Id);
                }
            }
        }

        [JsonIgnore]
        public virtual string ShortId
        {
            get
            {
                return string.IsNullOrEmpty(Id) || Id.Length != 32 ? string.Empty : Id.Substring(24);
            }
        }

        [DataMember(Name = "createdAt", IsRequired = false)]
        public DateTime CreatedAt
        {
            get
            {
                return _createdAt;
            }
            set
            {
                if (_createdAt != value)
                {
                    _createdAt = value;
                    RaisePropertyChanged(() => CreatedAt);
                }
            }
        }

        [DataMember(Name = "updatedAt", IsRequired = false)]
        public DateTime UpdatedAt
        {
            get
            {
                return _updatedAt;
            }
            set
            {
                if (_updatedAt != value)
                {
                    _updatedAt = value;
                    RaisePropertyChanged(() => UpdatedAt);
                }
            }
        }

        protected bool _completed;
        [JsonIgnore]
        public virtual bool Completed
        {
            get
            {
                return _completed;
            }
            set
            {
                if (value != _completed)
                {
                    _completed = value;
                    RaisePropertyChanged(() => Completed);
                    RaisePropertyChanged(() => NotCompleted);
                }

            }
        }

        [JsonIgnore]
        public bool NotCompleted
        {
            get { return !Completed; }
        }
        [JsonIgnore]
        public virtual bool HasChanged
        {
            get;
        }

        [JsonIgnore]
        public virtual string ExternalError
        {
            get
            {
                return _externalError;
            }
            set
            {
                if (_externalError != value)
                {
                    _externalError = value;
                    RaisePropertyChanged(() => ExternalError);
                }
            }
        }

        [DataMember(Name = "dependant", IsRequired = false)]
        public object Dependant
        {
            get
            {
                return _dependant;
            }
            set
            {
                if (_dependant != value)
                {
                    _dependant = value;
                    RaisePropertyChanged(() => Dependant);
                }
            }
        }
        public event PropertyChangedEventHandler PropertyChanged;

        public static string GetPropertyName<T>(Expression<Func<T>> e)
        {
            var member = (MemberExpression)e.Body;
            return member.Member.Name;
        }

        protected virtual void RaisePropertyChanged<T>(Expression<Func<T>> propertyExpression)
        {
            RaisePropertyChanged(GetPropertyName(propertyExpression));
        }

        protected void RaisePropertyChanged(String propertyName)
        {
            PropertyChangedEventHandler temp = PropertyChanged;
            if (temp != null)
            {
                temp(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        public virtual string ToJson()
        {
            return string.Empty;
        }

        public static object FromJson(string strDic)
        {
            return null;
        }

        public virtual void Refresh()
        {
        }
    }
}
