using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Accounting.Configurations
{
    public class BS__EMS_VESTING_TMPLT_SEGMENT_Configurations : EntityTypeConfiguration<BS__EMS_VESTING_TMPLT_SEGMENT>
    {
        public BS__EMS_VESTING_TMPLT_SEGMENT_Configurations()
        {

            Property(e => e.VESTINGTEMPLATEID)
                .HasPrecision(38, 0);


            Property(e => e.SEGMENTID)
                .HasPrecision(38, 0);


            Property(e => e.PERCENTVESTED)
                .HasPrecision(38, 0);


            Property(e => e.UNITTYPE)
                .IsFixedLength()
                .IsUnicode(false);


            Property(e => e.NBRUNITS)
                .HasPrecision(38, 0);


            Property(e => e.FREQUENCY)
                .IsFixedLength()
                .IsUnicode(false);


            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
