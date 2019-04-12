using System.ComponentModel;

namespace EM.BusinessLogic.Companies.Enums
{
    public enum  MarketPrice
    {
        [Description("Show Zero")]
        ShowZero, //=> Z
        [Description("Use Underlying Security")]
        UseUnderlyingSecurity, //-> U
        [Description("Choose Security")]
        ChooseSecurity //=> S
    }
}
