using System;
using EM.BusinessLogic.Interfaces;
using System.Collections.Generic;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Communications.Validation;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Enums;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Communications
{
    public class Document : BaseEntity, IFuncClass
    {
        public Document()
        {
            Links = new List<DocumentLink>();
        }
        public string Type { get; set; }
        public int CompanyId { get; set; }
        public string DocumentCode { get; set; }
        public string DocumentName { get; set; }
        public string DocumentDescription { get; set; }
        public byte[] DocumentData { get; set; }
        public string FileName { get; set; }
        public string ContentType { get; set; }
        public int FileSize { get; set; }
        public string LinkedTo { get; set; }
        public bool PublicFlag { get; set; }
        public bool AcceptanceRequired { get; set; }
        public bool MergeTypeDocument { get; set; }
        public bool RestrictDocument { get; set; }
        public bool IsSecurityCertificate { get; set; }
        public bool IsSecurityIssueCertificate { get; set; }
        public DateTime EffectiveDate { get; set; }
        public DateTime? LastModified { get; set; }
        public DocumentCategory Category { get; set; }
        public List<DocumentLink> Links { get; set; }
        public bool GrantPackageDocument { get; set; }

        [Transaction]
        public ISaveResult Save(IDocumentRepository documentRepository,int companyId, int userId, int roleId, byte[] fileData = null)
        {
            if (this.CompanyId == 0)
                this.CompanyId = companyId;
            
            this.Type = roleId == (int)RoleEnum.Stock_Option_Admin ? "LTIP" : "ESPP";

            var validator = new DocumentValidator();
            var validation = validator.Validate(this);
            if (validation.IsValid)
            {
                return documentRepository.PersistDocument(companyId, userId, this.Id, this, fileData);
            }

            var errFac = new ResultErrorFactory();
            return errFac.GetErrorResult(validation);
        }

        [Transaction]
        public ISaveResult SaveOgcDocument(IDocumentRepository documentRepository,int companyId, int userId, byte[] fileData = null)
        {
            if (CompanyId == 0)
                CompanyId = companyId;

            Type = null;
            EffectiveDate = new DateTime(1900, 1, 1);

            var validator = new DocumentValidator();
            var validation = validator.Validate(this);
            if (validation.IsValid)
            {
                return documentRepository.PersistDocument(companyId, userId, Id, this, fileData);
            }

            var errFac = new ResultErrorFactory();
            return errFac.GetErrorResult(validation);
        }
    }
}
