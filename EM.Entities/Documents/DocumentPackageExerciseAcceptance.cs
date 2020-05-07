using EM.Entities.Documents.Enums;
using EM.Entities.Lookups;

namespace EM.Entities.Documents
{
    public class DocumentPackageExerciseAcceptance : DOCUMENT_PACKAGE
    {
        public override DocumentPackageType DocumentPackageType { get { return DocumentPackageType.ExerciseAcceptance; } }
        public string NAME
        {
            get
            {
                return BS__LOOKUP_VALUE_ExercisePackageCode?.VALUE;
            }
            set
            {
                if (BS__LOOKUP_VALUE_ExercisePackageCode != null)
                {
                    BS__LOOKUP_VALUE_ExercisePackageCode.VALUE = value;
                }
            }
        }
        public string DESCRIPTION
        {
            get
            {
                return BS__LOOKUP_VALUE_ExercisePackageCode?.DESCRIPTION;
            }
            set
            {
                if (BS__LOOKUP_VALUE_ExercisePackageCode != null)
                {
                    BS__LOOKUP_VALUE_ExercisePackageCode.DESCRIPTION = value;
                }
            }
        }
        public decimal EXERCISEPACKAGECODEID { get; set; }
        
        public virtual BS__LOOKUP_VALUE BS__LOOKUP_VALUE_ExercisePackageCode { get; set; }
    }
}
