using EM.DTO.Documents.Enums;
using EM.Entities.Lookups;

namespace EM.Entities.Documents
{
    public class DocumentPackageExerciseAgreement : DOCUMENT_PACKAGE
    {
        public override PackageType PackageType { get { return PackageType.ExerciseAgreement; } }
        public decimal? EXERCISEPACKAGECODEID { get; set; }
        
        public virtual BS__LOOKUP_VALUE BS__LOOKUP_VALUE_ExercisePackageCode { get; set; }
    }
}
