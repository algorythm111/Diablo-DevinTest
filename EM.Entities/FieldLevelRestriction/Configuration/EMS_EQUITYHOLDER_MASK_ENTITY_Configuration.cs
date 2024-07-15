using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.FieldLevelRestriction.Configuration
{
    public class EMS_EQUITYHOLDER_MASK_ENTITY_Configuration : EntityTypeConfiguration<EMS_EQUITYHOLDER_MASK_ENTITY>
    {
        public EMS_EQUITYHOLDER_MASK_ENTITY_Configuration()
        {
            // Property mappings
            Property(e => e.MASKID)
                .HasColumnName("MASKID")
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity)
                .IsRequired();

            Property(e => e.MASKNAME)
                .HasColumnName("MASKNAME")
                .HasMaxLength(50)
                .IsRequired();

            Property(e => e.COMPANYID)
                .HasColumnName("COMPANYID")
                .IsRequired();

            Property(e => e.ISDELETED)
                .HasColumnName("ISDELETED")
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
