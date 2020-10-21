using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Analytics.Configurations
{
    public class EMS_CARVE_OUT_ALLOCATION_Configuration: EntityTypeConfiguration<EMS_CARVE_OUT_ALLOCATION>
    {
        public EMS_CARVE_OUT_ALLOCATION_Configuration()
        {
            Property(x => x.ALLOCATION)
                .IsRequired()
                .HasPrecision(3,2);

            Property(x => x.ALLOCATIONNAME)
               .IsRequired();

            Property(x => x.PERCENTALLOCATED)
                .IsRequired()
                .HasPrecision(3, 2);

            Property(x => x.ALLOCATIONDATE)
                .IsRequired();

            Property(x => x.COMMENTDESCR)
                .IsOptional();

            HasRequired(x => x.CARVEOUT)
                .WithMany(x => x.EMS_CARVE_OUT_ALLOCATIONS)
                .HasForeignKey(c => c.CARVEOUTID);

            HasRequired(x => x.COMPANY)
                .WithMany()
                .HasForeignKey(c => c.COMPANYID);

            HasRequired(x => x.CREATEDBYUSER)
                .WithMany()
                .HasForeignKey(c => c.CREATEDBYUSERID);

            HasRequired(x => x.LASTMODUSER)
               .WithMany()
               .HasForeignKey(c => c.LASTMODUSERID);
        }
    }
}
