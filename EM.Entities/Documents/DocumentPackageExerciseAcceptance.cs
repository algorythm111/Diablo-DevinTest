using EM.BusinessLogic.Documents.Enums;
using EM.Entities.Lookups;

namespace EM.Entities.Documents
{
    public class DocumentPackageExerciseAcceptance : DOCUMENT_PACKAGE
    {
        public override PackageType PackageType { get { return PackageType.ExerciseAcceptance; } }
        public decimal? EXERCISEPACKAGECODEID { get; set; }
        
        public virtual BS__LOOKUP_VALUE BS__LOOKUP_VALUE_ExercisePackageCode { get; set; }
    }
}
