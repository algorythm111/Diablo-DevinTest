using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Awards.Configurations
{
    public class BS__EMS_NQSO_STATE_LIMITATIONS_Configuration : EntityTypeConfiguration<BS__EMS_NQSO_STATE_LIMITATIONS>
    {
        public BS__EMS_NQSO_STATE_LIMITATIONS_Configuration()
        {
            
                Property(e => e.STATEID)
                .HasPrecision(38, 0);

            
                Property(e => e.LIMITATIONVALUE)
                .HasPrecision(6, 2);

            
                Property(e => e.LIMITATIONCATEGORYID)
                .HasPrecision(38, 0);

            
                Property(e => e.CLAIMSJURISDICTION)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.PROVIDESEXEMPTION)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                HasMany(e => e.BS__EMS_RESTRICTION_EXEMPTED)
                .WithRequired(e => e.BS__EMS_NQSO_STATE_LIMITATIONS)
                .HasForeignKey(e => new { e.STATEID, e.LIMITATIONCATEGORYID });
        }
    }
}
