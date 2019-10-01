using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Accounting.Configurations
{
    public class BS__EMS_VESTING_SCHED_SEGMENT_Configuration : EntityTypeConfiguration<BS__EMS_VESTING_SCHED_SEGMENT>
    {
        public BS__EMS_VESTING_SCHED_SEGMENT_Configuration()
        {
            Property(e => e.VESTINGSCHEDULEID)
                .HasPrecision(38, 0);

            Property(e => e.SEGMENTID)
                .HasPrecision(38, 0);

            
                Property(e => e.PERCENTVESTED);
            
                Property(e => e.FREQUENCY)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.NBRUNITS)
                .HasPrecision(38, 0);

            
                Property(e => e.FAIRVALUE)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.SHARESVESTED)
                .HasPrecision(38, 0);

            
                Property(e => e.EVF)
                .HasPrecision(38, 0);

            
                Property(e => e.SHARESCANCELLED)
                .HasPrecision(38, 0);

            
                Property(e => e.INCREMENTALSHARES)
                .HasPrecision(38, 0);

            
                Property(e => e.PERFORMANCEFACTOR)
                .HasPrecision(38, 0);

            
                Property(e => e.TRANCHEID)
                .HasPrecision(38, 0);


                Property(e => e.CASHDEU)
                .HasPrecision(38, 0);

                Property(e => e.CASHDEUINTEREST)
                    .HasPrecision(38, 0);
        }


    }
}
