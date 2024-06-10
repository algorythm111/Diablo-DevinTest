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
    public class BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PROCESS_Configuration : EntityTypeConfiguration<BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PROCESS>
    {
        public BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PROCESS_Configuration()
        {
            // Table and key mappings
            //ToTable("BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PROCESS")

            Property(x => x.BATCHNO)
                .IsRequired();

            Property(x => x.STATUSREMARKS)
                .HasMaxLength(4000)
                .IsOptional();

            Property(x => x.STATUS)
                .IsOptional();

            HasKey(x => x.BATCHNO);

            HasRequired(x => x.BS__EMS_USER)
                .WithMany(u => u.BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PROCESS)
                .HasForeignKey(x => x.TRIGGEREDBY)
                .WillCascadeOnDelete(false);

            HasRequired(x => x.BS__EMS_COMPANY)
                .WithMany(u => u.BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PROCESS)
                .HasForeignKey(x => x.COMPANYID)
                .WillCascadeOnDelete(true);

            HasRequired(x => x.BS__EMS_STOCK_OPTION_PLAN)
                .WithMany(u => u.BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PROCESS)
                .HasForeignKey(x => x.PLANID)
                .WillCascadeOnDelete(true);

            //HasMany(x => x.BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PARTITION)
            //    .WithOptional(u => u.BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PROCESS)
            //    .HasForeignKey(x => x.BATCHNO)
            //    .WillCascadeOnDelete(true);

            //HasMany(x => x.BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_REPORT)
            //    .WithOptional(u => u.BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PROCESS)
            //   // .HasForeignKey(k => k.BATCHNO)
            //    .WillCascadeOnDelete();

            //HasMany(x => x.BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_FAILURE_RECORDS)
            //    .WithOptional(u => u.BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PROCESS)
            //   // .HasForeignKey(k => k.BATCHNO)
            //    .WillCascadeOnDelete();
        }
    }
}
