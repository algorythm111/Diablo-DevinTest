using System;

namespace EM.DTO.Common
{
    public class AddressDTO
    {
        public int Id { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.HomeAddressLine1)]
        public string AddressLine1 { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.HomeAddressLine2)]
        public string AddressLine2 { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.HomeAddressLine3)]
        public string AddressLine3 { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.HomeAddressLine4)]
        public string AddressLine4 { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.HomeCity)]
        public string City { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.HomeState)]
        public string State { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.HomeState)]
        public string StateCode { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.HomeDistrict)]
        public string District { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.HomeZipCode)]
        public string PostalCode { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.Country)]
        public string Country { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.Country)]
        public string CountryCode { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.HomePhone)]
        public string Phone { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.HomeCellPhone)]
        public string CellPhone { get; set; }
        public string Fax { get; set; }
        public string AddressType { get; set; }
        public DateTime AsOfDate { get; set; }
        public DateTime ToDate { get; set; }
        public string TaxGroup { get; set; }
    }
}
