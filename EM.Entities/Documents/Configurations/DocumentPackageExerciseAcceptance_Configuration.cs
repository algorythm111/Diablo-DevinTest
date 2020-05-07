using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Documents.Configurations
{
    public class DocumentPackageExerciseAcceptance_Configuration : EntityTypeConfiguration<DocumentPackageExerciseAcceptance>
    {
        public DocumentPackageExerciseAcceptance_Configuration()
        {
            HasRequired(x => x.BS__LOOKUP_VALUE_ExercisePackageCode).WithMany().HasForeignKey(x => x.EXERCISEPACKAGECODEID);
            Ignore(x => x.DESCRIPTION);
            Ignore(x => x.NAME);
            Property(x => x.EXERCISEPACKAGECODEID).HasPrecision(38, 0);
        }
    }
}
