using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.FieldLevelRestriction.Configuration
{
    public class EMS_EQUITYHOLDER_MASK_USER_MAPPING_Configuration : EntityTypeConfiguration<EMS_EQUITYHOLDER_MASK_USER_MAPPING>
    {
        public EMS_EQUITYHOLDER_MASK_USER_MAPPING_Configuration()
        {
            // Property mappings
            Property(e => e.ID)
                .HasColumnName("ID")
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity)
                .IsRequired();
        }
    }
}
