using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Workflow.Configurations
{
    public class EMS_WORKFLOW_NOTIFICATION_Configuration : EntityTypeConfiguration<EMS_WORKFLOW_NOTIFICATION>
    {
        public EMS_WORKFLOW_NOTIFICATION_Configuration()
        {

            Property(e => e.NOTIFICATIONID)
            .HasPrecision(38, 0);


            Property(e => e.FROMADDRESS)
            .IsUnicode(false);


            Property(e => e.SUBJECT)
            .IsUnicode(false);


            Property(e => e.MESSAGE)
            .IsUnicode(false);


            Property(e => e.LASTMODUSERID)
            .HasPrecision(38, 0);


            Property(e => e.COMPANYID)
            .HasPrecision(38, 0);


            Property(e => e.ITEMCODEID)
            .HasPrecision(38, 0);

            Property(e => e.DAYSBEFOREEVENT)
            .HasPrecision(38, 0);

            Property(e => e.ENABLENOTIFICATION)
            .IsUnicode(false);

            Property(e => e.USESYSTEMMESSAGE)
                .IsFixedLength()
                .IsUnicode(false);
        }
    }
}
