using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Analytics.Configurations
{
    public class SCENARIO_ADJUSTMENT_Configuration : EntityTypeConfiguration<EMS_SCENARIO_ADJUSTMENT>
    {
        public SCENARIO_ADJUSTMENT_Configuration()
        {

            Property(x => x.ADJUSTMENTNAME)
                .HasMaxLength(55)
                .IsRequired();

            Property(x => x.ADJUSTMENTAMOUNT)
                .HasPrecision(25, 12);

            HasRequired(x => x.OUTCOME_SCENARIO)
               .WithMany(x => x.SCENARIO_ADJUSTMENTS)
               .HasForeignKey(x => x.SCENARIOID);

        }
    }
}
