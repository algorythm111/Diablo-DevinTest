using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Plans.Configurations
{
    public class EMS_TRANCHE_ACCELERATION_Configuration : EntityTypeConfiguration<EMS_TRANCHE_ACCELERATION>
    {
        public EMS_TRANCHE_ACCELERATION_Configuration()
        {
            
                Property(e => e.TRANCHEACCID)
                .HasPrecision(38, 0);

            
                Property(e => e.GRANTID)
                .HasPrecision(38, 0);

            
                Property(e => e.RSAWARDID)
                .HasPrecision(38, 0);

            
                Property(e => e.PLANID)
                .HasPrecision(38, 0);

            
                Property(e => e.EQUITYHOLDERID)
                .HasPrecision(38, 0);

            
                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.RETELIGIBLEAGE)
                .HasPrecision(38, 0);

            
                Property(e => e.TRANCHESTOACCELERATE)
                .HasPrecision(38, 0);

            
                Property(e => e.AWARDTYPECODE)
                .IsUnicode(false);
        }
    }
}
