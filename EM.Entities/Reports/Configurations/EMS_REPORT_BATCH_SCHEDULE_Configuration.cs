using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Reports.Configurations
{
    public class EMS_REPORT_BATCH_SCHEDULE_Configuration : EntityTypeConfiguration<EMS_REPORT_BATCH_SCHEDULE>
    {
        public EMS_REPORT_BATCH_SCHEDULE_Configuration()
        {
            
              Property(e => e.REPORTBATCHSCHEDULEID)
              .HasPrecision(38, 0);

            
                Property(e => e.REPORTBATCHID)
                .HasPrecision(38, 0);

            
                Property(e => e.INTERVAL)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.INTERVALTYPE)
                .IsUnicode(false);

            
                Property(e => e.JOBREQUESTER)
                .IsUnicode(false);

            
                Property(e => e.RUNCOMPUTEFVFIRST)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.BATCHPRIORITY)
                .HasPrecision(38, 0);

            
                Property(e => e.POSTEDFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.EXTERNALUSERFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.USERID)
                .HasPrecision(38, 0);

            
                Property(e => e.ROLEID)
                .HasPrecision(38, 0);

            
                Property(e => e.MQMESSAGEFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.NOTIFYME)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.EMAILADDRESS)
                .IsUnicode(false);

            
                Property(e => e.ISBATCHCOMPLETE)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.EVENTSCHEDULEID)
                .HasPrecision(38, 0);

            
                Property(e => e.DESCRIPTION)
                .IsUnicode(false);

            
                Property(e => e.PERIODTYPE)
                .HasPrecision(38, 0);

            
                Property(e => e.PERIODCOUNTER)
                .HasPrecision(38, 0);

            
                Property(e => e.STATE)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.FTPFLAG)
                .IsFixedLength()
                .IsUnicode(false);

                Property(e => e.DELAYBATCHINDAYS);
        }
    }
}
