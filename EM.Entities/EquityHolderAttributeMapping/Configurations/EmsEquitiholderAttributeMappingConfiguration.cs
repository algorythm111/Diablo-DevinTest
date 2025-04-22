using EM.Entities.EquityHolderAttribute;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.EquityHolderAttributeMapping.Configurations
{

    public class EmsEquitiholderAttributeMappingConfiguration : EntityTypeConfiguration<EMS_EQUITYHOLDER_ATTRIBUTE_MAPPING>
    {
        private const string DefaultTableName = "EMS_EQUITYHOLDER_ATTRIBUTE_MAPPING";
        public EmsEquitiholderAttributeMappingConfiguration(string tableName = DefaultTableName)
        {
            ToTable(tableName)
               .HasKey(e => e.ID);

            // Property Mappings
            Property(e => e.ID)
                .HasColumnName("ID")
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity)
                .IsRequired();

            Property(e => e.ENTITYID)
                .HasColumnName("ENTITYID")
                .IsRequired();

            Property(e => e.ATTRIBUTEID)
                .HasColumnName("ATTRIBUTEID")
                .IsRequired();

            Property(e => e.COMPANYID)
                .HasColumnName("COMPANYID")
                .HasPrecision(38, 0)
                .IsRequired();

            Property(v => v.LASTMODDATETIME)
                .HasColumnName("LASTMODDATETIME")
                .IsRequired();

            Property(v => v.LASTMODUSERID)
                .HasPrecision(38, 0)
                .HasColumnName("LASTMODUSERID");
        }
    }
}
