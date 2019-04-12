using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Integrations.Configurations
{
    public class EMS_INTG_Configuration : EntityTypeConfiguration<EMS_INTG>
    {
        public EMS_INTG_Configuration()
        {
            
                Property(e => e.INTGID)
                .HasPrecision(38, 0);

            
                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.PROVIDERID)
                .HasPrecision(38, 0);

            
                Property(e => e.INTGTYPEID)
                .HasPrecision(38, 0);

            
                Property(e => e.CONNECTIONID)
                .HasPrecision(38, 0);

            
                Property(e => e.SCHEDULEID)
                .HasPrecision(38, 0);

            
                Property(e => e.ENABLED)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.INTGTARGETTYPEID)
                .HasPrecision(38, 0);

            
                HasMany(e => e.EMS_INTG_DATASET)
                .WithRequired(e => e.EMS_INTG)
                .WillCascadeOnDelete(false);

            
                HasMany(e => e.EMS_INTG_EVENT_LOG)
                .WithRequired(e => e.EMS_INTG)
                .WillCascadeOnDelete(false);

            
                HasMany(e => e.EMS_INTG_VALIDATION_ERRORS)
                .WithRequired(e => e.EMS_INTG)
                .WillCascadeOnDelete(false);
        }
    }
}
