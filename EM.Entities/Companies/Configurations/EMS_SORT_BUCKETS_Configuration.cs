using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Companies.Configurations
{
    public class EMS_SORT_BUCKETS_Configuration : EntityTypeConfiguration<EMS_SORT_BUCKETS>
    {
        public EMS_SORT_BUCKETS_Configuration()
        {
            Property(e => e.BUCKETID)
                .HasPrecision(38, 0);

            Property(e => e.BUCKETNAME)
                .IsUnicode(false);

            Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            Property(e => e.BUCKETPOSITION)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
