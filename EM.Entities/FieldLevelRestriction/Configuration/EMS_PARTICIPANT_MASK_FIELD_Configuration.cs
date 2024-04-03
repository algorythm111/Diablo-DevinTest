using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.FieldLevelRestriction.Configuration
{
    public class EMS_PARTICIPANT_MASK_FIELD_Configuration : EntityTypeConfiguration<EMS_PARTICIPANT_MASK_FIELD>
    {
        public EMS_PARTICIPANT_MASK_FIELD_Configuration()
        {
            // Property mappings
            Property(e => e.FIELDID)
                .HasColumnName("FIELDID")
                .IsRequired();

            Property(e => e.GROUPID)
                .HasColumnName("GROUPID");

            Property(e => e.DISPLAYNAME)
                .HasColumnName("DISPLAYNAME")
                .HasMaxLength(50)
                .IsRequired();

            Property(e => e.TABLENAME)
                .HasColumnName("TABLENAME")
                .HasMaxLength(50)
                .IsRequired();

            Property(e => e.COLUMNNAME)
                .HasColumnName("COLUMNNAME")
                .HasMaxLength(50)
                .IsRequired();

            Property(e => e.LASTMODUSERID)
                .HasColumnName("LASTMODUSERID")
                .IsRequired();

            Property(e => e.LASTMODDATETIME)
                .HasColumnName("LASTMODDATETIME")
                .IsRequired();
        }
    }
}
