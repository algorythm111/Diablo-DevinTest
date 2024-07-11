using EM.BusinessLogic.CapControls.Enum;
using EM.Entities.ParticipantAttribute;
using EM.Utilities.Extensions;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.BatchStatus.Configurations
{
    public class BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PROCESS_Configuration : EntityTypeConfiguration<BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PROCESS>
    {
        public BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PROCESS_Configuration()
        {
            // Table and key mappings
            ToTable("BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PROCESS")
                .HasKey(x => x.BATCHNO);

            Property(x => x.BATCHNO)
                .HasPrecision(38, 0)
                .IsRequired();

            Property(x => x.ENDTIME)
                .IsOptional();

            Property(x => x.TRIGGEREDBY)
                .IsOptional();

            Property(x => x.COMPANYID)
                .IsRequired();

            Property(x => x.PLANID)
                .IsRequired();

            Property(x => x.STATUSREMARKS)
                .HasMaxLength(4000)
                .IsOptional();

            Property(x => x.STATUS)
                .IsOptional();

            Property(x => x.PARTITIONSIZE)
                .IsOptional();

            HasRequired(x => x.BS__EMS_COMPANY)
                .WithMany(u => u.BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PROCESS)
                .HasForeignKey(x => x.COMPANYID)
                .WillCascadeOnDelete(true);

            HasRequired(x => x.BS__EMS_STOCK_OPTION_PLAN)
                .WithMany(u => u.BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PROCESS)
                .HasForeignKey(x => x.PLANID)
                .WillCascadeOnDelete(true);
        }
    }
}

