using System.Collections.Generic;
using Kit.Localization;

namespace Kit.Settings
{
    public interface ISetting
    {
        public string Name { get; }
        public TextData NameTextData { get; }
        
        public TextData CurrentValueTextData();

        public void Apply();

        public void LoadValue();
        public void ResetValue();
    }
}