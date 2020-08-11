using EM.BusinessLogic.Documents.Factories.Models;
using EM.BusinessLogic.Documents.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Documents.Factories.Interfaces
{
    public interface IDocumentManagementQueryFactory
    {
        IDocumentPackageQueryContainer<PackageDtoQuery> GetPackageSummaryQueries();
    }
}
