using EM.Entities.ContImp;
using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.CustomImports.Configurations
{
    public class CONTIMP_FILE_Configuration : EntityTypeConfiguration<CONTIMP_FILE>
    {
        public CONTIMP_FILE_Configuration()
        {
            ToTable("CONTIMP_FILE");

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
