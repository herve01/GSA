
namespace GSA.Model
{
    public class ImageData : ModelBase
    {
        public ImageData()
        {
            
        }

        private string _title;
        private string _description;
        private byte[] _data;

        public string Title
        {
            get => _title;
            set
            {
                if (value != _title)
                {
                    _title = value;
                    RaisePropertyChanged(() => Title);
                }
            }
        }
        public string Description
        {
            get => _description;
            set
            {
                if (value != _description)
                {
                    _description = value;
                    RaisePropertyChanged(() => Description);
                }
            }
        }
        public byte[] Data
        {
            get => _data;
            set
            {
                if (value != _data)
                {
                    _data = value;
                    RaisePropertyChanged(() => Data);
                }
            }
        }
        
    }
}
