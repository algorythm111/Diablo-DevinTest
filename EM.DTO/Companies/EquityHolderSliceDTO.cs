using System;

namespace EM.DTO.Companies
{
    public class EquityHolderSliceDTO
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string CompanyName { get; set; }
        public string EmailAddress { get; set; }
        public string Phone { get; set; }
        public string DisplayName { get; set; }
        public string EquityHolderCode { get; set; }
        public string Title { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public bool IsLinkedToCompanyContact { get; set; }
    }
}
