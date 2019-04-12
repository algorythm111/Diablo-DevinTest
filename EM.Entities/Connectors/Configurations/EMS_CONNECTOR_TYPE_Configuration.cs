using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Connectors.Configurations
{
    public class EMS_CONNECTOR_TYPE_Configuration : EntityTypeConfiguration<EMS_CONNECTOR_TYPE>
    {
        public EMS_CONNECTOR_TYPE_Configuration()
        {
            Property(e => e.CONNECTORTYPEID)
                .HasPrecision(38, 0);
            Property(e => e.CONNECTORTYPECODE)
                .IsUnicode(false);
            Property(e => e.LASTMODUESRID)
                .HasPrecision(38, 0);
            HasMany(e => e.EMS_CONNECTOR)
                .WithRequired(e => e.EMS_CONNECTOR_TYPE)
                .WillCascadeOnDelete(false);
        }
    }
}
