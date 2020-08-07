using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Preclearance.Configurations
{
    public class PRECLEARANCE_REQUEST_Configuration : EntityTypeConfiguration<PRECLEARANCE_REQUEST>
    {
        public PRECLEARANCE_REQUEST_Configuration()
        {
            Property(e => e.PRECLEARANCEID)
                .HasPrecision(38, 0);

            Property(e => e.EQUITYHOLDERID)
                .HasPrecision(38, 0);

            Property(e => e.GRANTID)
                .HasPrecision(38, 0);

            Property(e => e.LOTID)
                .HasPrecision(38, 0);

        }
    }
}
