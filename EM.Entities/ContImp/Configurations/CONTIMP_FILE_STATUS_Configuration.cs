using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.ContImp.Configurations
{
    public  class CONTIMP_FILE_STATUS_Configuration : EntityTypeConfiguration<CONTIMP_FILE_STATUS>
    {
        public CONTIMP_FILE_STATUS_Configuration()
        {
            ToTable("CONTIMP_FILE_STATUS");

            Property(e => e.NAME).IsUnicode(false);

            Property(e => e.FILESTATUSID).HasPrecision(38, 0);
        }
    }
}
