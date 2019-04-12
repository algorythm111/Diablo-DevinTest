using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Companies.Enums;

namespace EM.Entities.Helpers
{
    public class FeeDescriptionTranslator
    {
        public FeeDescription TranslateFeeDescription(string feeDescription)
        {
            switch (feeDescription.Trim())
            {
                case "Shipping and Handling per Transaction":
                    return FeeDescription.ShippingAndHandling;
                case "Broker Fee per Transaction": 
                    return FeeDescription.Broker;
                case "Transaction Fee":
                    return FeeDescription.Transaction;
                case "DWAC Fee per Transaction":
                    return FeeDescription.DWAC;
                case "Wire Fee per Transaction":
                    return FeeDescription.Wire;
                default:
                    throw new ArgumentException("Cannot translate " + feeDescription + " to a FeeDescription enum");
            }
        }

        public string TranslateFeeDescription(FeeDescription feeDescription)
        {
            switch (feeDescription)
            {
                case FeeDescription.ShippingAndHandling:
                    return "Shipping and Handling per Transaction";
                case FeeDescription.Broker:
                    return "Broker Fee per Transaction";
                case FeeDescription.Transaction:
                    return "Transaction Fee";
                case FeeDescription.DWAC:
                    return "DWAC Fee per Transaction";
                case FeeDescription.Wire:
                    return "Wire Fee per Transaction";
                default:
                    throw new ArgumentException("Cannot translate " + feeDescription + " to a FeeDescription enum");
            }
        }
    }
}
