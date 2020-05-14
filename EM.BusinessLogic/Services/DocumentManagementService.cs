using EM.BusinessLogic.Documents;
using EM.BusinessLogic.Documents.DocPackages;
using EM.BusinessLogic.Documents.DocPackages.Validation;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace EM.BusinessLogic.Services
{
    public class DocumentManagementService : IDocumentManagementService
    {
        private readonly IDocumentManagementRepository _documentManagementRepository;

        public DocumentManagementService(IDocumentManagementRepository documentManagementRepository)
        {
            _documentManagementRepository = documentManagementRepository;
        }

        public void AttachFiles(IList<Document> documents, HttpFileCollection files)
        {
            if (files?.AllKeys != null)
            {
                if (documents == null) documents = new List<Document>();
                HttpPostedFile file;
                foreach (var key in files.AllKeys)
                {
                    file = HttpContext.Current.Request.Files[key];
                    if (file.ContentLength <= 0) continue;
                    var buffer = new byte[file.ContentLength];
                    file.InputStream.Read(buffer, 0, file.ContentLength);
                    var matching = documents.Where(x => x.FileName == file.FileName).ToList();
                    if (matching.Count <= 0)
                    {
                        documents.Add(new Document()
                        {
                            ContentType = file.ContentType,
                            Data = buffer,
                            FileName = file.FileName,
                            Name = file.FileName,
                            Ordinal = (ushort)(documents.Select(x => x.Ordinal).DefaultIfEmpty().Max() + 1)
                        });
                        continue;
                    }
                    foreach (var document in matching)
                    {
                        document.ContentType = file.ContentType;
                        document.Data = buffer;
                    }
                }
            }
        }

        public ISaveResult Save(GrantAcceptance package, int userId, int companyId)
        {
            if (package.IsValid)
            {
                if (!package.Id.HasValue)
                {
                    var saveResult = CreatePackage(package, companyId, userId);
                    return saveResult;
                }

                // persist their updated data
                var updateResult = UpdatePackage(package, companyId, userId);

                return updateResult;
            }

            var result = new GrantAcceptanceValidator().Validate(package);
            package.IsValid = result.IsValid;
            if (result.IsValid)
            {
                var saveResult = Save(package, userId, companyId);
                return saveResult;
            }
            var errFac = new ResultErrorFactory();
            return errFac.GetErrorResult(result);
        }

        private ISaveResult CreatePackage(GrantAcceptance package, int userId, int companyId)
        {
            throw new NotImplementedException();
        }

        private ISaveResult UpdatePackage(GrantAcceptance package, int userId, int companyId)
        {
            throw new NotImplementedException();
        }
    }
}
