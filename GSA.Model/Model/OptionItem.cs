using System;
using System.Windows.Input;

namespace GSA.Model
{
    public class OptionItem : ModelBase, ICloneable
    {
        public string Name { get; set; }
        public string ToolTip { get; set; }
        public string IconPathData { get; set; }
        public string Description { get; set; }
        public int Place { get; set; }

        public OptionItem()
        {
            IsEnabled = true;
        }

        public object Clone()
        {
            return MemberwiseClone();
        }
    }

    public class ActionItem : ModelBase
    {
        public ActionItem()
        {
            IsVisible = true;
        }
        public string Content { get; set; }
        public ICommand Command { get; set; }

        private bool isVisible;
        public bool IsVisible
        {
            get => isVisible;
            set
            {
                if (value != isVisible)
                {
                    isVisible = value;
                    RaisePropertyChanged(() => IsVisible);
                }
            }
        }
    }
}
