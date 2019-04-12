using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Accounting.Configurations
{
    public class EMS_OPTIONS_EXPECTED_LIFE_Configuration : EntityTypeConfiguration<EMS_OPTION_EXPECTED_LIFE>
    {
        public EMS_OPTIONS_EXPECTED_LIFE_Configuration()
        {

                Property(e => e.OPTIONEXPECTEDLIFEID)
                .HasPrecision(38, 0);


                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);


                Property(e => e.EXPERIENCEGROUPID)
                .HasPrecision(38, 0);


                Property(e => e.VESTINGYEARS)
                .HasPrecision(38, 0);


                Property(e => e.STATISTICALEXPECTEDLIFEFACTOR)
                .HasPrecision(38, 0);


                Property(e => e.EXPECTEDLIFE)
                .HasPrecision(38, 0);


                Property(e => e.VESTINGYEARSFACTOR)
                .HasPrecision(38, 0);


                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);


                Property(e => e.ALLEXPERIENCEGROUPS)
                .IsFixedLength()
                .IsUnicode(false);


                Property(e => e.ALLVESTINGYEARS)
                .IsFixedLength()
                .IsUnicode(false);


                Property(e => e.SAMPLEYEARS)
                .HasPrecision(38, 0);


                Property(e => e.DAYSAFTERVESTFLAG)
                .IsFixedLength()
                .IsUnicode(false);


                Property(e => e.DAYSAFTERVEST)
                .HasPrecision(38, 0);

        }
    }
}
