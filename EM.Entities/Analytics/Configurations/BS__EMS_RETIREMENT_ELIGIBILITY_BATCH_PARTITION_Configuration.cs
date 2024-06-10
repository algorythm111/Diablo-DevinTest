using EM.BusinessLogic.CapControls.Enum;
using EM.Entities.ParticipantAttribute;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Analytics.Configurations
{
    public class BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PARTITION_Configuration : EntityTypeConfiguration<BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PARTITION>
    {
        public BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PARTITION_Configuration()
        {
            // Table and key mappings
            ToTable("BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PARTITION")
              .HasKey(x => x.ID);//new { x.BATCHNO, x.TOTALGRANTS}).Ignore(x=>x.BATCHNO).Ignore(x => x.TOTALGRANTS);

            Property(x => x.ID)
                .IsRequired();
            Property(x => x.BATCHNO)
                .IsRequired();

            Property(x => x.TOTALGRANTS)
                .IsRequired();

            Property(x => x.PROCESSEDGRANTS)
                .IsOptional();

            Property(x => x.PARTITIONSIZE)
                .IsOptional();

            Property(x => x.COMPLETEDTIME)
                .IsOptional();

            HasRequired(x => x.BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PROCESS)
                .WithMany(x => x.BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PARTITION)
                .HasForeignKey(x => x.BATCHNO)
                .WillCascadeOnDelete(true);
        }
    }
}
