using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Workflow.Configurations
{
    public class EMS_JOB_QUEUE_Configuration : EntityTypeConfiguration<EMS_JOB_QUEUE>
    {
        public EMS_JOB_QUEUE_Configuration()
        {
            
                Property(e => e.JOBID)
                .HasPrecision(38, 0);

            
                Property(e => e.JOBTYPE)
                .HasPrecision(38, 0);

            
                Property(e => e.JOBPRIORITY)
                .HasPrecision(38, 0);

            
                Property(e => e.JOBSTATUS)
                .IsUnicode(false);

            
                Property(e => e.JOBNAME)
                .IsUnicode(false);

            
                Property(e => e.JOBREQUESTER)
                .IsUnicode(false);

            
                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.BATCHSCHEDULEID)
                .HasPrecision(38, 0);

            
                Property(e => e.BATCHID)
                .HasPrecision(38, 0);

            
                Property(e => e.BATCHNAME)
                .IsUnicode(false);

            
                Property(e => e.JOBDEPID)
                .HasPrecision(38, 0);

            
                Property(e => e.JOBDEPIDFLG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.SERVICENAME)
                .IsUnicode(false);

            
                Property(e => e.MACHINENAME)
                .IsUnicode(false);

            
                Property(e => e.USERID)
                .HasPrecision(38, 0);

            
                Property(e => e.ROLEID)
                .HasPrecision(38, 0);

            
                Property(e => e.JOBCOMPANYNAME)
                .IsUnicode(false);

            
                Property(e => e.JOBCLIENTCOMPANYID)
                .IsUnicode(false);

                Property(e => e.RECORDSPROCESSED);
        }
    }
}
