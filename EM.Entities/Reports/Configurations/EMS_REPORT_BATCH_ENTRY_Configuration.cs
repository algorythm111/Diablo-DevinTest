using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Reports.Configurations
{
    public class EMS_REPORT_BATCH_ENTRY_Configuration : EntityTypeConfiguration<EMS_REPORT_BATCH_ENTRY>
    {
        public EMS_REPORT_BATCH_ENTRY_Configuration()
        {
            
            Property(e => e.REPORTBATCHENTRYID)
            .HasPrecision(38, 0);

            
            Property(e => e.REPORTBATCHID)
            .HasPrecision(38, 0);

            
            Property(e => e.REPORTCODE)
            .IsUnicode(false);

            
            Property(e => e.REPORTPROCESSINGORDER)
            .HasPrecision(38, 0);

            
            Property(e => e.CREATECSVFLAG)
            .IsFixedLength()
            .IsUnicode(false);

            
            Property(e => e.CSVFILENAME)
            .IsUnicode(false);


            Property(e => e.CREATECCSVFLAG)
                .IsFixedLength()
                .IsUnicode(false);


            Property(e => e.CCSVFILENAME)
                .IsUnicode(false);

            Property(e => e.CREATEPDFFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
            Property(e => e.PDFFILENAME)
            .IsUnicode(false);

            
            Property(e => e.SUMMARYONLYFLAG)
            .IsFixedLength()
            .IsUnicode(false);

            
            Property(e => e.LASTMODUSERID)
            .HasPrecision(38, 0);

            Property(e => e.CREATECSVZIPFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.CSVZIPFILENAME)
                .IsUnicode(false);

            Property(e => e.CREATECCSVZIPFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.CCSVZIPFILENAME)
                .IsUnicode(false);

            Property(e => e.CREATETSVZIPFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.TSVZIPFILENAME)
                .IsUnicode(false);
        }
    }
}
