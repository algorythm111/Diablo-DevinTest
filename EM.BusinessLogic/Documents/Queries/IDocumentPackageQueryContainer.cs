using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Documents.Queries
{
    public interface IDocumentPackageQueryContainer<T>
    {
        Expression<Func<DistributionPackageQuery, T>> DistSelector { get; }
        Expression<Func<DocumentPackageQuery, T>> ExerciseSelector { get; }
        Expression<Func<DocumentPackageQuery, T>> GrantSelector { get; }
        Expression<Func<CertificateRepresentationPackageQuery, T>> CertificateRepresentationSelector { get; }
        Expression<Func<DocumentPackageQuery, T>> SeedCapitalSelector { get; }
        Expression<Func<DocumentPackageQuery, T>> SignatureSelector { get; }
        Expression<Func<StandAlonePackageQuery, T>> StandAloneSelector { get; }
    }
}
