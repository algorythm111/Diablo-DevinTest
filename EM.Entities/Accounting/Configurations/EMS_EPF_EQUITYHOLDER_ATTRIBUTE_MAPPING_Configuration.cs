using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Accounting.Configurations
{
    public class EMS_EPF_EQUITYHOLDER_ATTRIBUTE_MAPPING_Configuration : EntityTypeConfiguration<EMS_EPF_EQUITYHOLDER_ATTRIBUTE_MAPPING>
    {
        public EMS_EPF_EQUITYHOLDER_ATTRIBUTE_MAPPING_Configuration()
        {
            Property(e => e.PERFORMANCEFACTORID)
                .IsRequired();

            Property(e => e.EQUITYHOLDERATTRIBUTEID)
                .IsRequired();

            Property(e => e.EQUITYHOLDERATTRIBUTEVALUE)
                .IsRequired();

            HasRequired(e => e.EMS_CE_PERFORMANCE)
                .WithMany()
                .HasForeignKey(e => e.PERFORMANCEFACTORID)
                .WillCascadeOnDelete(true);

            HasRequired(e => e.EMS_EQUITYHOLDER_ATTRIBUTE)
                .WithMany()
                .HasForeignKey(e => e.EQUITYHOLDERATTRIBUTEID)
                .WillCascadeOnDelete(true);
        }
    }
}
