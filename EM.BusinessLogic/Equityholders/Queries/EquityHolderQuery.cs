using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Equityholders.Queries
{
    public class EquityHolderQuery
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string HomeCellPhone { get; set; }
        public decimal? Department { get; set; }
        public decimal? ExperienceGroup { get; set; }
        public string EquityHolderCode { get; set; }
        public string EquityHolderStatus { get; set; }
        public string FirstName { get; set; }
        public decimal? JobTitle { get; set; }
        public DateTime? HireDate { get; set; }
        public string LastName { get; set; }
        public string MiddleName { get; set; }
        public string Relationship { get; set; }
        public decimal? Subsidiary { get; set; }
        public DateTime? TerminationDate { get; set; }
        public string DisplayName { get; set; }
    }
}
