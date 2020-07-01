using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Equityholders.Configurations
{
    public class EMS_EQH_TAX_DISTRIBUTION_Configuration : EntityTypeConfiguration<EMS_EQH_TAX_DISTRIBUTION>
    {
        public EMS_EQH_TAX_DISTRIBUTION_Configuration()
        {
            this.Property(e => e.EQUITYHOLDERID)
                .IsRequired()
                .HasPrecision(38, 0);

            this.Property(e => e.ID)
                .IsRequired()
                .HasPrecision(38, 0);

            this.Property(e => e.DISTRIBUTIONAMOUNT)
                .IsRequired();

            this.Property(e => e.DISTRIBUTIONDATE)
                .IsRequired();

            this.Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
