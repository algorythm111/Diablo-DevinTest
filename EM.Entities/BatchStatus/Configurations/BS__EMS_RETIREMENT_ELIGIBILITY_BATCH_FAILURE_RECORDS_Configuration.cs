using EM.BusinessLogic.CapControls.Enum;
using EM.Entities.ParticipantAttribute;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.BatchStatus.Configurations
{
    public class BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_FAILURE_RECORDS_Configuration : EntityTypeConfiguration<BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_FAILURE_RECORDS>
    {
        public BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_FAILURE_RECORDS_Configuration()
        {
            // Table and key mappings
            ToTable("BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_FAILURE_RECORDS")
                .HasKey(x => x.ID);

            Property(x => x.ID)
                .IsRequired();

            Property(x => x.BATCHNO)
                .HasPrecision(38, 0)
                .IsRequired();

            Property(x => x.RETRYNUMBER)
                .IsOptional();

            Property(x => x.GRANTNO)
                .IsOptional();

            Property(x => x.ERRORDETAILS)
                .HasMaxLength(4000)
                .IsOptional();

            Property(x => x.TIMESTAMP)
                .IsOptional();

            HasRequired(x => x.BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PROCESS)
                .WithMany(x => x.BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_FAILURE_RECORDS)
                .HasForeignKey(x => x.BATCHNO)
                .WillCascadeOnDelete(true);
        }
    }
}

