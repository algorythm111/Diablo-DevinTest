using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Accounting.Configurations
{
    public class EMS_RS_PERFHYBRID_SCHEDULE_Configuration : EntityTypeConfiguration<EMS_RS_PERFHYBRID_SCHEDULE>
    {
        public EMS_RS_PERFHYBRID_SCHEDULE_Configuration()
        {
            // Property mappings
            Property(e => e.ID)
                .HasColumnName("ID")
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity)
                .IsRequired();

            Property(e => e.PERFSCHEDULEID)
                .IsOptional();


            Property(e => e.PARENTPERFSCHEDULEID)
                .IsOptional();

            Property(e => e.CYCLENUMBER)
                .IsOptional();

            Property(e => e.CYCLESTARTDATE)
                .IsOptional();
        }
    }
}
