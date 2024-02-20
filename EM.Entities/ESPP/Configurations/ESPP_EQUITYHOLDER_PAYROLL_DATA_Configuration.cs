using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.ESPP.Configurations
{
    public class ESPP_EQUITYHOLDER_PAYROLL_DATA_Configuration : EntityTypeConfiguration<ESPP_EQUITYHOLDER_PAYROLL_DATA>
    {
        public ESPP_EQUITYHOLDER_PAYROLL_DATA_Configuration()
        {

            Property(e => e.EQUITYHOLDERID)
                .HasPrecision(38, 0);

            Property(e => e.ANNUALSALARY)
                .HasPrecision(38, 0);

            Property(e => e.PAYPERIODFREQUENCY)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            Property(e => e.ANNUALSALARYCURRENCY)
                .HasMaxLength(3)
                .IsFixedLength()
                .IsUnicode(false);
        }
    }
}
