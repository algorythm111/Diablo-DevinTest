using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Plans.Configurations
{
    public class EMS_PERFORMANCE_EQUITYHOLDER_ATTRIBUTE_MAPPING_Configuration : EntityTypeConfiguration<EMS_PERFORMANCE_EQUITYHOLDER_ATTRIBUTE_MAPPING>
    {
        public EMS_PERFORMANCE_EQUITYHOLDER_ATTRIBUTE_MAPPING_Configuration()
        {
            Property(e => e.EMSPERFORMANCEFLAGID)
                .IsRequired();

            Property(e => e.EQUITYHOLDERATTRIBUTEID)
                .IsRequired();

            Property(e => e.EQUITYHOLDERATTRIBUTEVALUE)
                .IsRequired();

            HasRequired(e => e.EMS_EXPECTED_VEST_FACTOR)
                .WithMany()
                .HasForeignKey(e => e.EMSPERFORMANCEFLAGID)
                .WillCascadeOnDelete(true);

            HasRequired(e => e.EMS_EQUITYHOLDER_ATTRIBUTE)
                .WithMany()
                .HasForeignKey(e => e.EQUITYHOLDERATTRIBUTEID)
                .WillCascadeOnDelete(true);
        }
    }
}
