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
    public class BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_FAILURE_RECORDS_Configuration : EntityTypeConfiguration<BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_FAILURE_RECORDS>
    {
        public BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_FAILURE_RECORDS_Configuration()
        {
            // Table and key mappings
            ToTable("BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_FAILURE_RECORDS")
                .HasKey(x => x.BATCHNO);

            Property(x => x.BATCHNO)
                .IsRequired();

            Property(x => x.RETRYNUMBER);

            Property(x => x.GRANTNO);

            Property(x => x.ERRORDETAILS);

            Property(x => x.TIMESTAMP);

            HasRequired(x => x.BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PROCESS)
                .WithMany(x => x.BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_FAILURE_RECORDS)
                .HasForeignKey(x => x.BATCHNO)
                .WillCascadeOnDelete(true);
        }
    }
}
