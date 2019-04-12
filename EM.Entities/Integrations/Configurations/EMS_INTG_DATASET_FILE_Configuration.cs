using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Integrations.Configurations
{
    public class EMS_INTG_DATASET_FILE_Configuration : EntityTypeConfiguration<EMS_INTG_DATASET_FILE>
    {
        public EMS_INTG_DATASET_FILE_Configuration()
        {
            Property(e => e.DATASETFILEID)
                .HasPrecision(38, 0);
            Property(e => e.DATASETID)
                .HasPrecision(38, 0);
            Property(e => e.FILETYPEID)
                .HasPrecision(38, 0);
            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

        }
    }
}
