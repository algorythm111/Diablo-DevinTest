using EM.Entities.ContImp;
using System.ComponentModel;
using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.CustomImports.Configurations
{
    public class CONTIMP_FILE_Configuration : EntityTypeConfiguration<CONTIMP_FILE>
    {
        public CONTIMP_FILE_Configuration()
        {
            ToTable("CONTIMP_FILE");

            Property(e => e.FILEID).HasPrecision(38, 0);

            Property(e => e.SOURCEFOLDER).IsUnicode(false);

            Property(e => e.GUIDFOLDER).IsUnicode(false);

            Property(e => e.SOURCEFILENAME).IsUnicode(false);

            Property(e => e.GUIDFILENAME).IsUnicode(false);

            Property(e => e.FILESIZE).HasPrecision(38, 0);

            Property(e => e.FILEHASH).IsUnicode(false);

            Property(e => e.QUEUEID).HasPrecision(38, 0);

            Property(e => e.STATUSID).HasPrecision(38, 0);

            Property(e => e.ERRORDETAIL).IsUnicode(false);

            Property(e => e.CONNECTORCOMPANYFILEID).HasPrecision(38, 0);

            Property(e => e.DUPLICATEMASTERID).HasPrecision(38, 0);

            HasOptional(e => e.EMS_CONNECTOR_COMPANY_FILE)
                .WithMany()
                .HasForeignKey(e => e.CONNECTORCOMPANYFILEID)
                .WillCascadeOnDelete(false);

            HasOptional(e => e.DUPLICATE_CONTIMP_FILE)
                .WithMany()
                .HasForeignKey(e => e.DUPLICATEMASTERID)
                .WillCascadeOnDelete(false);

            HasOptional(e => e.CONTIMP_FILE_STATUS)
                .WithMany()
                .HasForeignKey(e => e.STATUSID)
                .WillCascadeOnDelete(false);
        }
    }
}
