using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Reports.Configurations
{
    public class EMS_EMPLOYEE_FORM_TO_ROLE_Configuration : EntityTypeConfiguration<EMS_EMPLOYEE_FORM_TO_ROLE>
    {

        public EMS_EMPLOYEE_FORM_TO_ROLE_Configuration()
        {
            Property(e => e.EMPLOYEEFORMID)
                .HasPrecision(38, 0);

            Property(e => e.ROLEID)
                .HasPrecision(38, 0);
        }
    }
}
