using System;
using System.Collections.Generic;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.ESPP.Enums;
using EM.BusinessLogic.ESPP.Validation;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation.Results;

namespace EM.BusinessLogic.ESPP
{
    public class ESPPLookup : BaseEntity
    {
        public int LookupId { get; set; }
        public int LookupCategoryId { get; set; }
        public int CompanyId { get; set; }
        public string Value { get; set; }
        public string Description { get; set; }
        public int? ParentLookupId { get; set; }
        public DateTime LastModDateTime { get; set; }
        public int LastModUserId { get; set; }
    }
}
