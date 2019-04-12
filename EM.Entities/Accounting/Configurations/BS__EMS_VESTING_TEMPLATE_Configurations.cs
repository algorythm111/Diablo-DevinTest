using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Accounting.Configurations
{
    public class BS__EMS_VESTING_TEMPLATE_Configurations : EntityTypeConfiguration<BS__EMS_VESTING_TEMPLATE>
    {
        public BS__EMS_VESTING_TEMPLATE_Configurations ()
        {

                Property(e => e.VESTINGTEMPLATEID)
                .HasPrecision(38, 0);


                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);


                Property(e => e.VESTINGTEMPLATENAME)
                .IsUnicode(false);


                Property(e => e.IMMEDIATEFLAG)
                .IsFixedLength()
                .IsUnicode(false);


                Property(e => e.USEASDEFAULT)
                .IsFixedLength()
                .IsUnicode(false);


                Property(e => e.VESTINGYEARS)
                .HasPrecision(38, 0);


                Property(e => e.LASTMODROLEID)
                .HasPrecision(38, 0);


                Property(e => e.LASTMODCOMPANYFIRMID)
                .HasPrecision(38, 0);


                Property(e => e.LASTMODEMPSALESREPID)
                .HasPrecision(38, 0);


                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);


                Property(e => e.VESTINGTEMPLATEDESC)
                .IsUnicode(false);

        }
    }
}
