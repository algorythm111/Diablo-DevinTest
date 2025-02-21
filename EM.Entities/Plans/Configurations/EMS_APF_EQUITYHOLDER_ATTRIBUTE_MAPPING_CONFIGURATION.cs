using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Plans.Configurations
{
    public class EMS_APF_EQUITYHOLDER_ATTRIBUTE_MAPPING_Configuration : EntityTypeConfiguration<EMS_APF_EQUITYHOLDER_ATTRIBUTE_MAPPING>
    {
        public EMS_APF_EQUITYHOLDER_ATTRIBUTE_MAPPING_Configuration()
        {
            Property(e => e.ANALYTICSPERFORMANCEFACTORID)
                .IsRequired();
            Property(e => e.EQUITYHOLDERATTRIBUTEID)
                .IsRequired();
            Property(e => e.EQUITYHOLDERATTRIBUTEVALUE)
                .IsRequired();
            HasRequired(e => e.EMS_ANALYTICS_PERFORMANCE_FACTOR)
                .WithMany()
                .HasForeignKey(e => e.ANALYTICSPERFORMANCEFACTORID)
                .WillCascadeOnDelete(true);
            HasRequired(e => e.EMS_EQUITYHOLDER_ATTRIBUTE)
                .WithMany()
                .HasForeignKey(e => e.EQUITYHOLDERATTRIBUTEID)
                .WillCascadeOnDelete(true);
        }
    }
}