using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.Taxes.Enums;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Taxes
{
    /// <summary>
    /// string to automapper enums
    /// </summary>
    public static class ReverseTaxEnumMapping
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="taxPaymentMethods"></param>
        /// <returns></returns>
        [Trace]
        public static List<TaxPaymentMethod> MapTaxPaymentMethodCollection(List<string> taxPaymentMethods)
        {
            return taxPaymentMethods.Select(item => item.GetValueFromDescription<TaxPaymentMethod>()).ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="taxPaymentMethod"></param>
        /// <returns></returns>
        [Trace]
        public static TaxPaymentMethod MapTaxPaymentMethod(string taxPaymentMethod)
        {
            return taxPaymentMethod.GetValueFromDescription<TaxPaymentMethod>();
        }


        /// <summary>
        /// Maps from TaxAddressApplication
        /// </summary>
        /// <param name="taxAddressApplication"></param>
        /// <returns></returns>
        [Trace]
        public static TaxAddressApplication MapTaxAddressApplication(string taxAddressApplication)
        {
            return taxAddressApplication.Split('-').FirstOrDefault().Trim().GetValueFromDescription<TaxAddressApplication>();
        }

        /// <summary>
        /// Maps from TaxItemType
        /// </summary>
        /// <param name="taxItemType"></param>
        /// <returns></returns>
        [Trace]
        public static TaxItemType MapTaxItemType(string taxItemType)
        {
            return taxItemType.GetValueFromDescription<TaxItemType>();
        }
    }
}