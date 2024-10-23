using System;
using EM.BusinessLogic.Interfaces;
using FluentValidation.Results;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Common
{
    public class ContactInfo : BaseEntity
    {
        public int CompanyId { get; set; }
        public string FirstName { get; set; }
        public string MiddleInitial { get; set; }
        public string LastName { get; set; }
        public Address Address { get; set; }
        public string OfficePhone { get; set; }
        public string HomePhone { get; set; }
        public string CellPhone { get; set; }
        public string FaxPhone { get; set; }
        public string Email { get; set; }

        public string Title { get; set; }
        public string ProfessionalDesignation { get; set; }

        public ContactInfo()
        {

        }

        public ContactInfo(int CompanyId, string FirstName, string MiddleInitial, string LastName, Address Address,
                           string OfficePhone, string HomePhone, string CellPhone, string FaxPhone, string Email, string Title, string ProfessionalDesignation)
        {

            this.FirstName = FirstName;
            this.MiddleInitial = MiddleInitial;
            this.LastName = LastName;
            this.Address = Address;
            this.OfficePhone = OfficePhone;
            this.HomePhone = HomePhone;
            this.CellPhone = CellPhone;
            this.FaxPhone = FaxPhone;
            this.Email = Email;
            this.Title = Title;
            this.ProfessionalDesignation = ProfessionalDesignation;

        }

        [Trace]
        public ValidationResult Validate()
        {
            throw new NotImplementedException();
        }
    }
}
