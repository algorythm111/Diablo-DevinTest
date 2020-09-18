using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Documents.Queries
{
    public class PackageQueryContainer<T> : IDocumentPackageQueryContainer<T>
    {
        public Expression<Func<DistributionPackageQuery, T>> DistSelector { get; set; }
        public Expression<Func<DocumentPackageQuery, T>> ExerciseSelector { get; set; }
        public Expression<Func<DocumentPackageQuery, T>> GrantSelector { get; set; }
        public Expression<Func<CertificateRepresentationPackageQuery, T>> CertificateRepresentationSelector { get; set; }
        public Expression<Func<DocumentPackageQuery, T>> SeedCapitalSelector { get; set; }
        public Expression<Func<DocumentPackageQuery, T>> SignatureSelector { get; set; }
        public Expression<Func<StandAlonePackageQuery, T>> StandAloneSelector { get; set; }
    }
}
