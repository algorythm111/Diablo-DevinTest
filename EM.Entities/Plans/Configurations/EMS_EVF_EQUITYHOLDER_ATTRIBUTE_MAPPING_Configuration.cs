using EM.Entities.Companies;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Plans.Configurations
{
    public class EMS_EVF_EQUITYHOLDER_ATTRIBUTE_MAPPING_Configuration : EntityTypeConfiguration<EMS_EVF_EQUITYHOLDER_ATTRIBUTE_MAPPING>
    {
        public EMS_EVF_EQUITYHOLDER_ATTRIBUTE_MAPPING_Configuration()
        {
            Property(e => e.EXPECTEDVESTFACTORID)
                .IsRequired();

            Property(e => e.EQUITYHOLDERATTRIBUTEID)
                .IsRequired();

            Property(e => e.EQUITYHOLDERATTRIBUTEVALUE)
                .IsRequired();

            HasRequired(e => e.EMS_EXPECTED_VEST_FACTOR)
                .WithMany()
                .HasForeignKey(e => e.EXPECTEDVESTFACTORID)
                .WillCascadeOnDelete(true);

            HasRequired(e => e.EMS_EQUITYHOLDER_ATTRIBUTE)
                .WithMany()
                .HasForeignKey(e => e.EQUITYHOLDERATTRIBUTEID)
                .WillCascadeOnDelete(true);
        }
    }
}
