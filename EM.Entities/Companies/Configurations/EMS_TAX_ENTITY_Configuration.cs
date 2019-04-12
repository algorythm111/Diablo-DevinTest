using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Companies.Configurations
{
    public class EMS_TAX_ENTITY_Configuration : EntityTypeConfiguration<EMS_TAX_ENTITY>
    {
        public EMS_TAX_ENTITY_Configuration()
        {
            Property(e => e.TAXENTITYID)
                .HasPrecision(38, 0);

            Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            Property(e => e.TAXENTITYCODE)
                .IsUnicode(false);

            Property(e => e.TAXENTITYDESCRIPTION)
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            Property(e => e.DEFAULTFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            HasMany(e => e.EMS_EQUITYHOLDER_TAX_ENTITY)
                .WithOptional(e => e.EMS_TAX_ENTITY)
                .WillCascadeOnDelete();
        }
    }
}
