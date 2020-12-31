using System;

namespace EM.BusinessLogic.Documents.Queries
{
    public class StandAlonePackageQuery : DocumentPackageQuery
    {
        public DateTimeOffset? EffectiveDate { get; set; }
    }
}
