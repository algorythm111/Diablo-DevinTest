using System;
using System.Collections.Generic;
using EM.BusinessLogic.Communications;
using EM.BusinessLogic.Interfaces.Results;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IDocumentRepository
    {
        //Get list of
        List<Document> GetAllDocuments(int companyId, string type = "LTIP");
        List<Document> GetDocumentList(int companyId, string type = "LTIP", string linkedTo = null, string linkDescription = null, string documentName = null, bool notDeleted = true, int? sourceId = null);

        //GET
        Document GetDocumentById(int companyId, int docId, string type = "LTIP", bool viewGrantPackage = false, int? grantId = null, bool? optionType = null);

        //POST, PUT
        ISaveResult PersistDocument(int companyId, int userId, int docId, Document document, byte[] fileData = null);

        //DELETE
        ISaveResult DeleteDocument(int companyId, int docId);

        //UTILITIES
        ISaveResult AddLink(int companyId, int documentId, string linkTypeId, int linkId, bool commitChanges);
        ISaveResult DeleteLink(int companyId, int documentId, int linkTypeId, int linkId);
        ISaveResult DeleteLinkType(int companyId, int documentId, int linkTypeId);
        ISaveResult DeleteAllLinks(int companyId, int docId, bool commitChanges);
        Dictionary<int, string> GetDocumentParticipants(int companyId, int docId);
        Dictionary<int, string> GetDocumentGrants(int companyId, int docId);
        Dictionary<int, string> GetDocumentAwards(int companyId, int docId);
        Dictionary<int, string> GetDocumentExercises(int companyId, int docId);
        Dictionary<int, string> GetDocumentSecurityIssue(int companyId, int docId);
        Dictionary<int, string> GetDocumentSecurity(int companyId, int docId);

        //OPTIONS
        Dictionary<string, Dictionary<int, string>> GetAvailableOptions(int companyId, string type = "LTIP");
        Dictionary<int, string> GetAvailableCategories();
        Dictionary<int, string> GetAvailableGrantPackageCodes(int companyId, string type = "LTIP");
        Dictionary<int, string> GetAvailableExercisePackageCodes(int companyId);
        Dictionary<int, string> GetAvailablePlans(int companyId);

        void TestPackageLink(); 
    }
}
