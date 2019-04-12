using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Workflow.Configurations
{
    public class EMS_IMP_ERROR_CODES_Configuration : EntityTypeConfiguration<EMS_IMP_ERROR_CODES>
    {
        public EMS_IMP_ERROR_CODES_Configuration()
        {
            Property(e => e.COLUMNID)
                .HasPrecision(38, 0);
            Property(e => e.FILETYPE)
                .IsUnicode(false);
            Property(e => e.ERRORCODE)
                .HasPrecision(38, 0);
            Property(e => e.ERRORMESSAGE)
                .IsUnicode(false);
        }
    }
}
