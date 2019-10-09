namespace EM.DTO.Users
{
    public class RoleDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int ParentRoleId { get; set; }
        public bool CompanyRequired { get; set; }
        public bool ProxyCompanyRequired { get; set; }
        public bool StandardRole { get; set; }
        public bool ProxyEquityHolderRequired { get; set; }
        public bool Active { get; set; }

    }
}
