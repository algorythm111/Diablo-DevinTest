using EM.BusinessLogic.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.CompanyContacts
{
    public class EquityHolderSlice : BaseEntity
    {
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string EquityHolderCode { get; set; }
        public string CompanyName { get; set; }
        public string EmailAddress { get; set; }
        public string Phone { get; set; }
        public string Title { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public bool IsLinkedToCompanyContact { get; set; }
        public string DisplayName
        {
            get
            {
                return $"{FirstName} {LastName} ({EquityHolderCode})";
            }
        }
    }
}
