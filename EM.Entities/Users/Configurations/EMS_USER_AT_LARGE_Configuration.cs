using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Users.Configurations
{
    public class EMS_USER_AT_LARGE_Configuration : EntityTypeConfiguration<EMS_USER_AT_LARGE>
    {
        public EMS_USER_AT_LARGE_Configuration()
        {
            Property(e => e.USERID)
                .HasPrecision(38, 0);
            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
