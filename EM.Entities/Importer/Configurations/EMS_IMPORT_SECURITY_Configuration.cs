using System.Data.Entity.ModelConfiguration;
using EM.Entities.Importer;

namespace EM.Entities.Workflow.Configurations
{
    public class EMS_IMPORT_SECURITY_Configuration : EntityTypeConfiguration<EMS_IMPORT_SECURITY>
    {
        public EMS_IMPORT_SECURITY_Configuration()
        {
            Property(e => e.ROLEID)
                .HasPrecision(38, 0);

            Property(e => e.MASTERINPUTID)
                .HasPrecision(38, 0);
        }
    }
}


