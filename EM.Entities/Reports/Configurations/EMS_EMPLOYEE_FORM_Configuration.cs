using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Reports.Configurations
{
    public class EMS_EMPLOYEE_FORM_Configuration : EntityTypeConfiguration<EMS_EMPLOYEE_FORM>
    {

        public EMS_EMPLOYEE_FORM_Configuration()
        {
            Property(e => e.EMPLOYEEFORMID)
            .HasPrecision(38, 0);

            Property(e => e.EMPLOYEEFORMDESCRIPTION)
            .IsUnicode(false);

            Property(e => e.EMPLOYEEFORM)
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            Property(e => e.COMPANYID)
                .HasPrecision(38, 0);
        }
    }
}
