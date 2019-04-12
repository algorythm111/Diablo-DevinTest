using System.ComponentModel;

namespace EM.BusinessLogic.Companies.Enums
{
    public enum FeeDescription
    {
		[Description("Shipping and Handling per Transaction")]
		ShippingAndHandling,
		[Description("Broker Fee per Transaction")]
		Broker,
		[Description("Transaction Fee")]
        Transaction,
		[Description("DWAC Fee per Transaction")]
		DWAC,
		[Description("Wire Fee per Transaction")]
        Wire
    }
}
