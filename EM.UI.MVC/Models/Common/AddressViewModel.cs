using System.ComponentModel;

namespace EM.UI.MVC.Models.Common
{
    public class AddressViewModel
    {
        [DisplayName("Address Type")]
        public string AddressType { get; set; }

        [DisplayName("Address Line 1")]
        public string Address1 { get; set; }

        [DisplayName("Address Line 2")]
        public string Address2 { get; set; }

        [DisplayName("Address Line 3")]
        public string Address3 { get; set; }

        [DisplayName("City")]
        public string City { get; set; }

        [DisplayName("State")]
        public string State { get; set; }

        [DisplayName("DistrictOrRegion")]
        public string DistrictOrRegion { get; set; }

        [DisplayName("PostalCode")]
        public string PostalCode { get; set; }

        [DisplayName("Country")]
        public string Country { get; set; }

        [DisplayName("PhoneNumber")]
        public string PhoneNumber { get; set; }

        [DisplayName("FaxNumber")]
        public string FaxNumber { get; set; }
    }
}