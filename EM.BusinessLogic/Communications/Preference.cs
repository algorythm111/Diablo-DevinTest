namespace EM.BusinessLogic.Communications
{
    public class Preference
    {
        public string Label { get; set; }
        public bool Value { get; set; }
        public bool Show { get; set; }
        public string Result => Value ? "Y" : "N";
    }
}