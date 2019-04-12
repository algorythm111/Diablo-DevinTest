using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Importer.Configurations
{
    public class IMP_RUNLOG_Configuration : EntityTypeConfiguration<IMP_RUNLOG>
    {
        public IMP_RUNLOG_Configuration()
        {
            
                Property(e => e.RUNLOGID)
                .HasPrecision(38, 0);

            
                Property(e => e.FILENAME)
                .IsUnicode(false);

            
                Property(e => e.CORRECTRECORDS)
                .HasPrecision(38, 0);

            
                Property(e => e.ERRORRECORDS)
                .HasPrecision(38, 0);

            
                Property(e => e.ERRORTYPES)
                .IsUnicode(false);

            
                Property(e => e.NOOFERRORS)
                .HasPrecision(38, 0);

            
                Property(e => e.FILESIZE_KB)
                .HasPrecision(12, 2);

            
                Property(e => e.ERRORMSG)
                .IsUnicode(false);

            
                Property(e => e.RECORDSREAD)
                .HasPrecision(38, 0);

            
                Property(e => e.STAGING)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.RECSINSTAGING)
                .HasPrecision(38, 0);

            
                Property(e => e.SERVICENAME)
                .IsUnicode(false);

            
                Property(e => e.MACHINENAME)
                .IsUnicode(false);

            
                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.FLAG_DELTA)
                .IsUnicode(false);

            
                Property(e => e.QUEUEID)
                .HasPrecision(38, 0);

            
                Property(e => e.SOURCE)
                .IsUnicode(false);
        }
    }
}
