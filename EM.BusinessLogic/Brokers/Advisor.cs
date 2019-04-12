using EM.BusinessLogic.Interfaces;

namespace EM.BusinessLogic.Brokers
{
    public class Advisor : BaseEntity
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MiddleName { get; set; }
        public string ProfessionalDesignation { get; set; }
        public string PhoneNumber { get; set; }
    }
}
