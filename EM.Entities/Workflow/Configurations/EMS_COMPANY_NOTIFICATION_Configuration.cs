using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Workflow.Configurations
{
    public class EMS_COMPANY_NOTIFICATION_Configuration : EntityTypeConfiguration<EMS_COMPANY_NOTIFICATION>
    {
        public EMS_COMPANY_NOTIFICATION_Configuration()
        {
            
                    Property(e => e.COMPANYID)
                    .HasPrecision(38, 0);

            
                Property(e => e.EEOPTIONNOTIFYFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.EERSNOTIFYFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.EEALLOWONLINEACK)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.SOANOTIFYOFEEACTIONFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.OPTIONAUTOACTIVATIONFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.RSAUTOACTIVATIONFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.ELECTRONICSIGNREQFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.OPTIONEXPIRE30)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.OPTIONEXPIRE60)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.OPTIONEXPIRE90)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.OPTIONEXPIRE180)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.EXERCISEAPPROVALNEEDED)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.EXERCISEAPPROVED)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.EXERCISEDENIED)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.EXERCISESETTLED)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.OPTIONEXPIRE14)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.RETELIGIBILITY15)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.RETELIGIBILITY30)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.RETELIGIBILITY60)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.SECTION16EVENT)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.RSTAXEVENT)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.SECURITYISSUE)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.EMPTERMEVENT)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.FUTURERSTAXABLEEVENT)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.BDBIFILEFAILURE)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.BDBIFILESUCCESS)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.EXPIRINGCERTIFICATE)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.HRPCSUCCESSNOERRORS)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.HRPCSUCCESSWITHERRORS)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.HRPCFAILURE)
                .IsFixedLength()
                .IsUnicode(false);

                Property(e => e.PARTICIPANTSUCCESS)
                .IsFixedLength()    
                .IsUnicode(false);

                Property(e => e.DEFAULTFROMADDRESS)
                    .IsUnicode(false);

                Property(e => e.ENABLESENDTOPARTICIPANT)
                    .IsFixedLength()
                    .IsUnicode(false);

                Property(e => e.ENABLESENDTOROLE)
                    .IsFixedLength()
                    .IsUnicode(false);

                Property(e => e.ENABLESENDTOEMAIL)
                    .IsFixedLength()
                    .IsUnicode(false);
        }
    }
}