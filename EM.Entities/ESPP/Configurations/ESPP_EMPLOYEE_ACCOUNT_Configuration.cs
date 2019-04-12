using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Syncfusion.DocIO.DLS;

namespace EM.Entities.ESPP.Configurations
{
    public class ESPP_EMPLOYEE_ACCOUNT_Configuration : EntityTypeConfiguration<ESPP_EMPLOYEE_ACCOUNT>
    {
        public ESPP_EMPLOYEE_ACCOUNT_Configuration()
        {
            Property(e => e.EQUITYHOLDERID)
                .HasPrecision(38, 0);

            Property(e => e.BROKERID)
                .HasPrecision(38, 0);

            Property(e => e.ACCOUNTNUMBER)
                .IsUnicode(false);

            Property(e => e.REGISTRATIONNAME)
                .IsUnicode(false);

            Property(e => e.ISSUANCETYPECODE)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.SHARELIMIT)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
