using EM.BusinessLogic.Interfaces;

namespace EM.BusinessLogic.Equityholders
{
    public class UserCodes : ICustomCodes
    {
        public int Id { get; set; }
        public string ObjectKey { get; set; }
        public string ObjectValue { get; set; }
        public string ControlType { get; set; }
        public bool IsRequired { get; set; }
        public string DefaultValue { get; set; }
        public string ValueFromCode { get; set; }
        public bool CheckboxValueFromCode { get; set; }
        public string TextType { get; set; }
        public bool IsChecked { get; set; }
    }
}