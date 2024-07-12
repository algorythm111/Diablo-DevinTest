
namespace EM.BusinessLogic.EquityHolderAttribute
{
    public abstract class EquityHolderAttributeBase
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsTracked { get; set; }
        public bool SecurityMatrixEnabled { get; set; }
        public bool Disable { get; set; }
    }
}
