using System.Linq;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    public class DocumentRepositoryTests : BaseTest
    {
        public int companyId = 106371;


        public DocumentRepositoryTests()
        {

        }

        #region document queries
        [Fact]
		public void GetDocumentList()
        {
            var documents = DocumentRepository.GetAllDocuments(companyId);
            Assert.NotEmpty(documents);
        }
        [Fact]
		public void SearchDocumentListByTypeGrant()
        {
            var documents = DocumentRepository.GetDocumentList(companyId, linkedTo: "grant");
            Assert.NotEmpty(documents);
        }

        [Fact]
        public void SearchDocumentListByTypeExercise()
        {
            var documents = DocumentRepository.GetDocumentList(companyId, linkedTo: "exercise");
            Assert.NotEmpty(documents);
        }

        [Fact]
        public void SearchDocumentListByLinkDescription()
        {
            var documents = DocumentRepository.GetDocumentList(companyId, linkDescription: "ant");
            Assert.NotEmpty(documents);
        }

        [Fact]
        public void SearchDocumentListByLinkDescription2()
        {
            var documents = DocumentRepository.GetDocumentList(companyId, linkDescription: "award");
            Assert.NotEmpty(documents);
        }
		
        [Fact]
        public void SearchDocumentListByDocumentName()
        {
            var documents = DocumentRepository.GetDocumentList(companyId, documentName: "test");
            Assert.NotEmpty(documents);
        }


        [Fact(Skip = "Ignore")]
        public void SearchDocumentListByTypeAndDocumentName()
        {
            var documents = DocumentRepository.GetDocumentList(companyId, linkedTo: "grant", documentName: "test");
            Assert.NotEmpty(documents);
        }

        [Fact]
		public void GetDocumentById()
        {
            var docId = DocumentRepository.GetAllDocuments(companyId).First().Id;
            var document = DocumentRepository.GetDocumentById(companyId, docId);

            Assert.NotNull(document);
        }
        #endregion

        #region DOCUMENT LINKS
        [Fact]
		public void GetDocumentParticipants()
        {
            int docId = 0;
            var documents = DocumentRepository.GetAllDocuments(companyId);
            foreach (var item in documents)
            {
                var getParticipants = DocumentRepository.GetDocumentParticipants(companyId, item.Id);
                if (getParticipants.Count > 0)
                {
                    docId = item.Id;
                    break;
                }
            }
            if (docId == 0)
                throw new System.IndexOutOfRangeException("No data at test platform");
            var participants = DocumentRepository.GetDocumentParticipants(companyId, docId);
            Assert.NotEmpty(participants);
        }

		[Fact]
		public void GetDocumentGrants()
        {
            int docId = 0;
            var documents = DocumentRepository.GetAllDocuments(companyId);
            foreach (var item in documents)
            {
                var getGrants = DocumentRepository.GetDocumentGrants(companyId, item.Id);
                if (getGrants.Count > 0)
                {
                    docId = item.Id;
                    break;
                }
            }
            if (docId == 0)
                throw new System.IndexOutOfRangeException("No data at test platform");
            var grants = DocumentRepository.GetDocumentGrants(companyId, docId);

            Assert.NotEmpty(grants);
        }

        [Fact]
        public void GetDocumentAwards()
        {
            int docId = 0;
            var documents = DocumentRepository.GetAllDocuments(companyId);
            foreach (var item in documents)
            {
                var getGrants = DocumentRepository.GetDocumentAwards(companyId, item.Id);
                if (getGrants.Count > 0)
                {
                    docId = item.Id;
                    break;
                }
            }
            if (docId == 0)
                throw new System.IndexOutOfRangeException("No data at test platform");
            var awards = DocumentRepository.GetDocumentAwards(companyId, docId);

            Assert.NotEmpty(awards);
        }

		[Fact]
		public void GetDocumentExercises()
        {
            int docId = 0;
            var documents = DocumentRepository.GetAllDocuments(companyId);
            foreach (var item in documents)
            {
                var getGrants = DocumentRepository.GetDocumentExercises(companyId, item.Id);
                if (getGrants.Count > 0)
                {
                    docId = item.Id;
                    break;
                }
            }
            if (docId == 0)
                throw new System.IndexOutOfRangeException("No data at test platform");
            var exercises = DocumentRepository.GetDocumentExercises(companyId, docId);

            Assert.NotEmpty(exercises);
        }
		
		[Fact(Skip = "Ignore")]
		public void GetDocumentSecurityIssues()
        {
            var docId = 63262;
            var securities = DocumentRepository.GetDocumentSecurityIssue(companyId, docId);
            Assert.NotEmpty(securities);
        }

        [Fact]
        public void GetDocumentSecurities()
        {
            var docId = 63262;
            var securities = DocumentRepository.GetDocumentSecurity(companyId, docId);
            Assert.NotEmpty(securities);
        }
        #endregion

        #region document options (categories, plans, grant pkg, etc)
        [Fact]
		public void GetCategories()
        {
            var categories = DocumentRepository.GetAvailableCategories();
            Assert.NotEmpty(categories);
        }

		[Fact]
		public void GetGrantPackageCodes()
        {
            var pkgCodes = DocumentRepository.GetAvailableGrantPackageCodes(companyId);
            Assert.NotEmpty(pkgCodes);
        }
		
		[Fact]
		public void GetExercisePackageCodes()
        {
            var pkgcodes = DocumentRepository.GetAvailableExercisePackageCodes(companyId);
            Assert.NotNull(pkgcodes);
        }

        [Fact]
        public void GetDocumentListABCC()
        {
            companyId = 106371;
            var documents = DocumentRepository.GetAllDocuments(companyId);

            Assert.NotEmpty(documents);
        }
        [Fact]
        public void SearchDocumentListByTypeGrantABCC()
        {
            companyId = 106371;
            var documents = DocumentRepository.GetDocumentList(companyId, linkedTo: "grant");
            Assert.NotEmpty(documents);
        }

        [Fact]
        public void GetPlans()
        {
            var plans = DocumentRepository.GetAvailablePlans(companyId);
            Assert.NotEmpty(plans);
        }

		[Fact]
		public void GetAvailableOptions()
        {
            var options = DocumentRepository.GetAvailableOptions(companyId);
            Assert.NotEmpty(options);
        }
        #endregion

    }
}
