using System;

namespace EM.DTO.Equityholders
{
    public class EquityHolderBeneficiaryDTO
    {
        public bool IsActive { get; set; }
        public int LookupId { get; set; }
        public int? CompanyContactId { get; set; }
        public string LookupValue { get; set; }
        public string FirstName { get; set; }
        public string MiddleInitial { get; set; }
        public string LastName { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string EmailAddress { get; set; }
        public string CellPhone { get; set; }
        public string AuthType { get; set; }
    }
}
