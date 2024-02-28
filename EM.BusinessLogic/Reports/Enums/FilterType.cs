using System.ComponentModel;

namespace EM.BusinessLogic.Reports.Enums
{
    public enum FilterType
    {
        [Description("Text")]
        Text,
        [Description("DropDown")]
        DropDown,
        [Description("DateRange")]
        DateRange,
        [Description("Checkbox")]
        Checkbox,
        [Description("CheckboxDropDown")]
        CheckboxDropDown,
        [Description("RadioList")]
        RadioList,
        [Description("SearchAndAdd")]
        SearchAndAdd,
        [Description("DatePicker")]
        DatePicker
    }
}
