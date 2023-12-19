using System.Collections.Generic;
using EM.DTO.Taxes;

namespace EM.DTO.Equityholders
{
    public class EquityHolderOptionsDTO
    {
        public EquityHolderOptionsDTO()
        {
            Citizenship = new Dictionary<int, string>();
            ExpatriateTaxStatuses = new Dictionary<int, string>();
            CompensationSources = new Dictionary<int, string>();
            CompensationSourcesCurrencies = new Dictionary<string, string>();
            ExerciseTaxTreatments = new Dictionary<int, string>();
            HomeCountries = new Dictionary<int, string>();
            HostCountries = new Dictionary<int, string>();
            Titles = new Dictionary<int, string>();
            TerminationTypes = new Dictionary<int, string>();
            Departments = new Dictionary<int, string>();
            Beneficiaries = new Dictionary<int, string>();
            Branches = new Dictionary<int, string>();
            Sections = new Dictionary<int, string>();
            Subsidiaries = new Dictionary<int, string>();
            TaxEntities = new Dictionary<int, string>();
            ExperienceGroups = new Dictionary<int, string>();
            SecurityHolderCategories = new Dictionary<int, string>();
            Relationships = new Dictionary<string, string>();
            Statuses = new Dictionary<string, string>();
            AddressStates = new Dictionary<int, string>();
            AddressDistricts = new Dictionary<int, string>();
            AddressCountries = new Dictionary<int, string>();
            UserCodes = new Dictionary<int, string>();
            AccountAssociation = new Dictionary<string, string>();
            AccountType = new Dictionary<string, string>();
        }
        public Dictionary<int, string> Citizenship { get; set; }
        public Dictionary<int, string> ExpatriateTaxStatuses { get; set; }
        public Dictionary<int, string> CompensationSources { get; set; }
        public Dictionary<string, string> CompensationSourcesCurrencies { get; set; }
        public Dictionary<int, string> ExerciseTaxTreatments { get; set; }
        public Dictionary<int, string> HomeCountries { get; set; }
        public Dictionary<int, string> HostCountries { get; set; }
        public Dictionary<int, string> Titles { get; set; }
        public Dictionary<int, string> TerminationTypes { get; set; }
        public Dictionary<int, string> Departments { get; set; }
        public Dictionary<int, string> Beneficiaries { get; set; }
        public Dictionary<int, string> Branches { get; set; }
        public Dictionary<int, string> Sections { get; set; }
        public Dictionary<int, string> Subsidiaries { get; set; }
        public Dictionary<int, string> TaxEntities { get; set; }
        public Dictionary<int, string> ExperienceGroups { get; set; }
        public Dictionary<int, string> SecurityHolderCategories { get; set; }
        public Dictionary<string, string> Relationships { get; set; }
        public Dictionary<string, string> Statuses { get; set; }
        public Dictionary<int, string> AddressStates { get; set; }
        public Dictionary<int, string> AddressDistricts { get; set; }
        public Dictionary<int, string> AddressCountries { get; set; }
        public Dictionary<int, string> UserCodes { get; set; }
        public Dictionary<string, string> AccountAssociation { get; set; }
        public Dictionary<string, string> AccountType { get; set; }
    }
}
