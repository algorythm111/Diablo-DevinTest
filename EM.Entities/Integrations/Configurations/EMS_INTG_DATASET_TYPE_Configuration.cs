using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Integrations.Configurations
{
    public class EMS_INTG_DATASET_TYPE_Configuration : EntityTypeConfiguration<EMS_INTG_DATASET_TYPE>
    {
        public EMS_INTG_DATASET_TYPE_Configuration()
        {
            Property(e => e.DATASETTYPEID)
                .HasPrecision(38, 0);
            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
            HasMany(e => e.EMS_INTG_DATASET)
                .WithRequired(e => e.EMS_INTG_DATASET_TYPE)
                .WillCascadeOnDelete(false);
        }
    }
}
