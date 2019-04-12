using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Plans.Configurations
{
    public class EMS_PLAN_Configuration : EntityTypeConfiguration<EMS_PLAN>
    {
        public EMS_PLAN_Configuration()
        {
            Property(e => e.EMSPLANID)
                .HasPrecision(38, 0);

            Property(e => e.SECURITYID)
                .HasPrecision(38, 0);

            Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            Property(e => e.EMSPLANNAME)
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            HasMany(e => e.EMS_AWARD)
                .WithOptional(e => e.EMS_PLAN)
                .WillCascadeOnDelete();

            HasOptional(e => e.EMS_PSU_PLAN_PARAMETERS)
                .WithRequired(e => e.EMS_PLAN)
                .WillCascadeOnDelete();
        }
    }
}
