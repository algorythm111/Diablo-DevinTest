using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Importer.Configurations
{
    public class IMP_LSSALES_STAGING_Configuration : EntityTypeConfiguration<IMP_LSSALES_STAGING>
    {
        public IMP_LSSALES_STAGING_Configuration()
        {
            ToTable("IMP_LSSALES_STAGING");
            HasKey(x => new { x.RUNLOGID, x.FILERECNUM });
            HasRequired(x => x.IMP_RUNLOG).WithMany().HasForeignKey(x => x.RUNLOGID);
            Property(x => x.FILERECNUM).HasPrecision(38, 0);
            Property(x => x.RUNLOGID).HasPrecision(38, 0);
            Property(x => x.CLIENTCOMPANYID).IsUnicode(false).HasMaxLength(50);
            Property(x => x.PARTICIPANTID).IsUnicode(false).HasMaxLength(25);
            Property(x => x.SALEDATE).IsUnicode(false).HasMaxLength(10);
            Property(x => x.NUMBEROFSHARES).HasPrecision(38, 0);
            Property(x => x.SALEPRICE).HasPrecision(38, 0);
            Property(x => x.LOTID).HasPrecision(38, 0);
            Property(x => x.RAWDATA).IsUnicode(false).HasMaxLength(1);
            Property(x => x.ERRORFLAG).IsUnicode(false).HasMaxLength(1);
            Property(x => x.Status).HasColumnName("STATUS");
        }
    }
}
