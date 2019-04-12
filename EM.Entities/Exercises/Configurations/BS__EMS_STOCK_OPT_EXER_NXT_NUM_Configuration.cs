using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Exercises.Configurations
{
    public class BS__EMS_STOCK_OPT_EXER_NXT_NUM_Configuration : EntityTypeConfiguration<BS__EMS_STOCK_OPT_EXER_NXT_NUM>
    {
        public BS__EMS_STOCK_OPT_EXER_NXT_NUM_Configuration()
        {
            Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            Property(e => e.NEXTNUMBER)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
