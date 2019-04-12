using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Importer.Configurations
{
    public class IMP_DETAILINPUT_Configuration : EntityTypeConfiguration<IMP_DETAILINPUT>
    {
        public IMP_DETAILINPUT_Configuration()
        {
            
                Property(e => e.DETAILINPUTID)
                .HasPrecision(38, 0);

            
                Property(e => e.MASTERINPUTID)
                .HasPrecision(38, 0);

            
                Property(e => e.FIELDNAME)
                .IsUnicode(false);

            
                Property(e => e.FIELDTYPE)
                .IsUnicode(false);

            
                Property(e => e.FIELDFORMAT)
                .IsUnicode(false);

            
                Property(e => e.STARTPOS)
                .HasPrecision(38, 0);

            
                Property(e => e.ENDPOS)
                .HasPrecision(38, 0);

            
                Property(e => e.STAGINGCOLUMNNAME)
                .IsUnicode(false);

            
                Property(e => e.MANDATORY)
                .IsUnicode(false);

            
                Property(e => e.COLUMNORDER)
                .HasPrecision(38, 0);

            
                Property(e => e.ALLOWEDVALUES)
                .IsUnicode(false);
        }
    }
}
