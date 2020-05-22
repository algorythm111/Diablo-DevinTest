using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Documents.Configurations
{
    public class DocumentPackageRecipientLinkExercise_Configuration : EntityTypeConfiguration<DocumentPackageRecipientLinkExercise>
    {
        public DocumentPackageRecipientLinkExercise_Configuration()
        {
            HasRequired(x => x.BS__EMS_STOCK_OPTION_EXERCISE).WithMany().HasForeignKey(x => x.EXERCISEID);
            Property(x => x.EXERCISEID).HasPrecision(38, 0).HasColumnName("ENTITYLINKID");
        }
    }
}
