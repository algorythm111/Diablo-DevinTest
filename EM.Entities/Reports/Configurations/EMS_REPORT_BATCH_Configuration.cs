using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Reports.Configurations
{
    public class EMS_REPORT_BATCH_Configuration : EntityTypeConfiguration<EMS_REPORT_BATCH>
    {
        public EMS_REPORT_BATCH_Configuration()
        {
            
              Property(e => e.REPORTBATCHID)
              .HasPrecision(38, 0);

            
                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.BATCHNAME)
                .IsUnicode(false);

            
                Property(e => e.DESTINATIONFOLDER)
                .IsUnicode(false);

            
                Property(e => e.APPENDJOBNBRFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.PREFIXCLIENTCOMPANYIDFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.INCLUDEFISCALPERIODCODEFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.ROLEID)
                .HasPrecision(38, 0);

            
                Property(e => e.INCLUDEDATEFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.FTPFLAG)
                .IsFixedLength()
                .IsUnicode(false);

                Property(e => e.SUPPRESSREPORTPARAMETERSONCSV)
                .IsFixedLength()
                .IsUnicode(false);


            Property(e => e.FTPDOMAIN)
                .IsUnicode(false);

            
                Property(e => e.FTPUSERNAME)
                .IsUnicode(false);

            
                Property(e => e.FTPPASSWORD)
                .IsUnicode(false);

            
                Property(e => e.RUNONCEBATCHFLAG)
                .IsFixedLength()
                .IsUnicode(false);
        }
    }
}
