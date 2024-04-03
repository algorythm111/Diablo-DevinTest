using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.FieldLevelRestriction.Configuration
{
    public class EMS_PARTICIPANT_MASK_GROUP_Configuration : EntityTypeConfiguration<EMS_PARTICIPANT_MASK_GROUP>
    {
        public EMS_PARTICIPANT_MASK_GROUP_Configuration()
        {
            // Property mappings
            Property(e => e.GROUPID)
                .HasColumnName("GROUPID")
                .IsRequired();

            Property(e => e.NAME)
                .HasColumnName("NAME")
                .HasMaxLength(50)
                .IsRequired();

            Property(e => e.GROUPLEVEL)
                .HasColumnName("GROUPLEVEL")
                .IsRequired();

            Property(e => e.PARENTGROUPID)
                .HasColumnName("PARENTGROUPID");

            Property(e => e.SHOWINDIVIDUALFIELDS)
                .HasColumnName("SHOWINDIVIDUALFIELDS")
                .HasMaxLength(1)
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
