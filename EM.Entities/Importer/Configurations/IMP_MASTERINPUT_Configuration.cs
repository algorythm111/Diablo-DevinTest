using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Importer.Configurations
{
    public class IMP_MASTERINPUT_Configuration : EntityTypeConfiguration<IMP_MASTERINPUT>
    {
        public IMP_MASTERINPUT_Configuration()
        {
            
                Property(e => e.MASTERINPUTID)
                .HasPrecision(38, 0);

            
                Property(e => e.DESCRIPTION)
                .IsUnicode(false);

            
                Property(e => e.FILETYPE)
                .IsUnicode(false);

            
                Property(e => e.STAGINGTABLE)
                .IsUnicode(false);

            
                Property(e => e.SPNAME)
                .IsUnicode(false);

            
                Property(e => e.PRIORITYORDER)
                .HasPrecision(38, 0);

            
                Property(e => e.FILEFORMAT)
                .IsUnicode(false);

            
                Property(e => e.DELIMITER)
                .IsUnicode(false);

            
                Property(e => e.PROGRAM)
                .IsUnicode(false);

            
                Property(e => e.CCIDFLAG)
                .IsUnicode(false);

            
                Property(e => e.EPNAME)
                .IsUnicode(false);

            
                Property(e => e.EXTENSION)
                .IsUnicode(false);

            
                HasMany(e => e.EMS_AUTOEX_COMPANY_LIST)
                .WithRequired(e => e.IMP_MASTERINPUT)
                .WillCascadeOnDelete(false);
        }
    }
}
