using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Importer.Configurations
{
    public class IMP_ERRORLOG_Configuration : EntityTypeConfiguration<IMP_ERRORLOG>
    {
        public IMP_ERRORLOG_Configuration()
        {
            
                Property(e => e.ERRORLOGID)
                .HasPrecision(38, 0);

            
                Property(e => e.RUNLOGID)
                .HasPrecision(38, 0);

            
                Property(e => e.KEYVALUE)
                .IsUnicode(false);

            
                Property(e => e.ROWNO)
                .HasPrecision(38, 0);

            
                Property(e => e.FIELDNAME)
                .IsUnicode(false);

            
                Property(e => e.FIELDVALUE)
                .IsUnicode(false);

            
                Property(e => e.ERRORTYPE)
                .IsUnicode(false);

            
                Property(e => e.ERRMSG)
                .IsUnicode(false);

            
                Property(e => e.STAGING)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.ERRCODE)
                .HasPrecision(38, 0);

            
                Property(e => e.DELETEDAWARD)
                .IsFixedLength()
                .IsUnicode(false);
        }
    }
}
