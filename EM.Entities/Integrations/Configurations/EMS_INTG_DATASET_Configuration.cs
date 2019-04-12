using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Integrations.Configurations
{
    public class EMS_INTG_DATASET_Configuration : EntityTypeConfiguration<EMS_INTG_DATASET>
    {
        public EMS_INTG_DATASET_Configuration()
        {
            Property(e => e.DATASETID)
                .HasPrecision(38, 0);
            Property(e => e.INTGID)
                .HasPrecision(38, 0);
            Property(e => e.DATASETTYPEID)
                .HasPrecision(38, 0);
            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
            HasMany(e => e.EMS_INTG_DATASET_FILE)
                .WithRequired(e => e.EMS_INTG_DATASET)
                .WillCascadeOnDelete(false);
        }
    }
}
