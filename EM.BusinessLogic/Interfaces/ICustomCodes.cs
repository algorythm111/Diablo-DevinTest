namespace EM.BusinessLogic.Interfaces
{
    public interface ICustomCodes
    {
        int Id { get; set; }
        string ObjectKey { get; set; }
        string ObjectValue { get; set; }
        string ControlType { get; set; }
        bool IsRequired { get; set; }
        string DefaultValue { get; set; }
        string ValueFromCode { get; set; }
        bool CheckboxValueFromCode { get; set; }
        string TextType { get; set; }
        bool IsChecked { get; set; }
    }
}