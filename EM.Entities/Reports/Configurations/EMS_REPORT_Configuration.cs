using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Reports.Configurations
{
    public class EMS_REPORT_Configuration : EntityTypeConfiguration<EMS_REPORT>
    {
        public EMS_REPORT_Configuration()
        {
            
                //Property(e => e.COMPANYID)
                //.HasPrecision(38, 0);

            
                Property(e => e.REPORTGROUP)
                .IsUnicode(false);

            
                Property(e => e.REPORTTITLE)
                .IsUnicode(false);

            
                Property(e => e.REPORTDESCRIPTION)
                .IsUnicode(false);

            
                Property(e => e.REPORTNAME)
                .IsUnicode(false);

            
                Property(e => e.REPORTCODE)
                .IsUnicode(false);

            
                Property(e => e.CSVFILENAME)
                .IsUnicode(false);

            
                Property(e => e.REPORTURL)
                .IsUnicode(false);

            
                Property(e => e.STANDARDREPORTFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.CATEGORYID)
                .HasPrecision(38, 0);

            
                Property(e => e.SUBCATEGORYID)
                .HasPrecision(38, 0);

            
                Property(e => e.STOREDPROCNAME)
                .IsUnicode(false);

            
                Property(e => e.AWARDTYPES)
                .IsUnicode(false);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.TEMPTBL)
                .IsUnicode(false);

            
                Property(e => e.PRINTLAYOUT)
                .IsUnicode(false);

            
                Property(e => e.PAPERSIZE)
                .IsUnicode(false);

            
                Property(e => e.POSTREPORTCODE)
                .IsUnicode(false);

            
                Property(e => e.REPORTBY)
                .IsUnicode(false);

            
                Property(e => e.COMPUTEFVEXPFLAG)
                .IsUnicode(false);

            
                Property(e => e.REPORTSOURCETYPEID)
                .HasPrecision(38, 0);

            
                Property(e => e.ENABLECSVFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.ENABLETXTFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.GENERATEDFROMDATASOURCE)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.SHOWALLCOMPANIESFORUSER)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.ISBIRTREPORT)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.ISCUSTOMBIRT)
                .IsFixedLength()
                .IsUnicode(false);

            HasMany(e => e.EMS_REPORT_AUDIENCE)
                .WithRequired(e => e.EMS_REPORT)
                .WillCascadeOnDelete(false);

            HasMany(e => e.EMS_REPORT_FREQUENCY)
                .WithRequired(e => e.EMS_REPORT)
                .WillCascadeOnDelete(false);

            HasMany(e => e.EMS_REPORT_COMPANY)
                .WithRequired(e => e.EMS_REPORT)
                .WillCascadeOnDelete(true);

        }
    }
}
