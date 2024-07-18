using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.FieldLevelRestriction.Configuration
{
    public class EMS_EQUITYHOLDER_MASK_GROUP_VALUE_Configuration : EntityTypeConfiguration<EMS_EQUITYHOLDER_MASK_GROUP_VALUE>
    {
        public EMS_EQUITYHOLDER_MASK_GROUP_VALUE_Configuration()
        {
            // Property mappings
            Property(e => e.ID)
                .HasColumnName("ID")
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity)
                .IsRequired();

            Property(e => e.MASKID)
                .HasColumnName("MASKID")
                .IsRequired();

            Property(e => e.GROUPID)
                .HasColumnName("GROUPID")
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
