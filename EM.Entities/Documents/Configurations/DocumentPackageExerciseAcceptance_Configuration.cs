using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Documents.Configurations
{
    public class DocumentPackageExerciseAcceptance_Configuration : EntityTypeConfiguration<DocumentPackageExerciseAcceptance>
    {
        public DocumentPackageExerciseAcceptance_Configuration()
        {
            HasOptional(x => x.BS__LOOKUP_VALUE_ExercisePackageCode).WithMany().HasForeignKey(x => x.EXERCISEPACKAGECODEID);
            Property(x => x.EXERCISEPACKAGECODEID).HasPrecision(38, 0);
        }
    }
}
