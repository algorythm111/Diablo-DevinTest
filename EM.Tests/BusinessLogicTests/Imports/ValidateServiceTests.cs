using EM.Entities.Helpers;
using EM.Imports.Common.DataAccess.Interfaces;
using EM.Imports.Common.Services;

namespace EM.Tests.BusinessLogicTests.Imports
{
    public class ValidateServiceTests
    {
        public static ValidateService CreateUUT(
            IImportDal importDal = null,
            WorkflowEnumTranslator workflowEnumTranslator = null)
        {
            return new ValidateService(
                importDal,
                workflowEnumTranslator);
        }
    }
}
