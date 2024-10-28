using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Users.Configurations
{
    public class EMS_GLOBAL_CACHE_Configuration : EntityTypeConfiguration<EMS_GLOBAL_CACHE>
    {
        public EMS_GLOBAL_CACHE_Configuration() 
        {
            ToTable("EMS_GLOBAL_CACHE")
                .HasKey(x => x.ID)
                .HasIndex(u => new { u.CACHEKEY})
                .IsUnique().HasName("EMS_GLOBAL_CACHE_UK");

            Property(x => x.ID)
                .IsRequired();

            Property(x => x.COMPANYID)
                .HasPrecision(38, 0);

            Property(x => x.CACHEKEY)
                .IsRequired();

            Property(x => x.CACHEVALUE)
                .HasMaxLength(2000)
                .IsRequired();

            Property(x => x.CACHEEXPIRY)
                .IsRequired();

            HasRequired(x => x.BS__EMS_COMPANY)
                .WithMany(u => u.EMS_GLOBAL_CACHE)
                .HasForeignKey(x => x.COMPANYID)
                .WillCascadeOnDelete(false);
        }
    }
}
