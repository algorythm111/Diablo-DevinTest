using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Integrations.Configurations
{
    public class EMS_INTG_VALIDATION_ERRORS_Configuration : EntityTypeConfiguration<EMS_INTG_VALIDATION_ERRORS>
    {
        public EMS_INTG_VALIDATION_ERRORS_Configuration()
        {
            Property(e => e.VALIDATIONID)
                .HasPrecision(38, 0);
            Property(e => e.INTGID)
                .HasPrecision(38, 0);
            Property(e => e.ERRORTEXT)
                .IsUnicode(false);
            Property(e => e.LINENUMBER)
                .HasPrecision(38, 0);
            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
            Property(e => e.SEVERITY)
                .IsUnicode(false);
        }
    }
}
