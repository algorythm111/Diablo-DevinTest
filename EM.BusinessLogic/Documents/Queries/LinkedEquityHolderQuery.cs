using EM.BusinessLogic.Lookup.Qeries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Documents.Queries
{
    public class LinkedEquityHolderQuery
    {
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string EquityHolderCode { get; set; }
        public string Relationship { get; set; }
        public string EquityHolderStatus { get; set; }
        public DateTime? HireDate { get; set; }
        public DateTime? TerminationDate { get; set; }
        public IQueryable<LookupCategoryQuery> JobTitles { get; set; }
        public IQueryable<LookupCategoryQuery> Departments { get; set; }
        public IQueryable<LookupCategoryQuery> ExperienceGroups { get; set; }
        public IQueryable<LookupCategoryQuery> Subsidiaries { get; set; }
    }
}
