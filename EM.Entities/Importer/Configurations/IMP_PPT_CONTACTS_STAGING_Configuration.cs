using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Importer.Configurations
{
    public class IMP_PPT_CONTACTS_STAGING_Configuration : EntityTypeConfiguration<IMP_PPT_CONTACTS_STAGING>
    {
        public IMP_PPT_CONTACTS_STAGING_Configuration()
        {
            ToTable("IMP_PPT_CONTACTS_STAGING");
            HasKey(x => new { x.RUNLOGID, x.FILERECNUM });
            HasRequired(x => x.IMP_RUNLOG).WithMany().HasForeignKey(x => x.RUNLOGID);
            Property(x => x.FILERECNUM).HasPrecision(38, 0);
            Property(x => x.EQUITYHOLDERCODE).IsUnicode(false).HasMaxLength(25);
            Property(x => x.CONTACTTYPE).IsUnicode(false).HasMaxLength(25);
            Property(x => x.FIRSTNAME).IsUnicode(false).HasMaxLength(50);
            Property(x => x.LASTNAME).IsUnicode(false).HasMaxLength(50);
            Property(x => x.PHONE).IsUnicode(false).HasMaxLength(50);
            Property(x => x.EMAIL).IsUnicode(false).HasMaxLength(150);
            Property(x => x.AUTHTYPE).IsUnicode(false).HasMaxLength(25);
            Property(x => x.RUNLOGID).HasPrecision(38, 0);
            Property(x => x.Status).HasColumnName("STATUS");
        }
    }
}
