namespace EM.DTO.Common
{
    public class ContactInfoDTO
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public string FirstName { get; set; }
        public string MiddleInitial { get; set; }
        public string LastName { get; set; }
        public AddressDTO Address { get; set; }
        public string OfficePhone { get; set; }
        public string HomePhone { get; set; }
        public string CellPhone { get; set; }
        public string FaxPhone { get; set; }
        public string Email { get; set; }

        public string Title { get; set; }
        public string ProfessionalDesignation { get; set; }
    }
}
