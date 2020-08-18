using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.LongShares.Configurations
{
    public class EMS_LONG_SHARES_LOT_Configuration : EntityTypeConfiguration<EMS_LONG_SHARES_LOT>
    {
        public EMS_LONG_SHARES_LOT_Configuration()
        {
            Property(e => e.LOTID)
                .HasPrecision(38, 0);

            Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            Property(e => e.EQUITYHOLDERID)
                .HasPrecision(38, 0);

            Property(e => e.SECURITYID)
                .HasPrecision(38, 0);

            Property(e => e.EXERCISEID)
                .HasPrecision(38, 0);

            Property(e => e.RSTAXABLEEVENTID)
                .HasPrecision(38, 0);

            Property(e => e.EMPLOYEETRANSACTIONID)
                .HasPrecision(38, 0);

            Property(e => e.NUMBEROFSHARES)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            Property(e => e.COSTBASIS)
                .HasPrecision(38, 0);

            HasMany(e => e.EMS_LONG_SHARES_TRANSACTION)
                .WithRequired(e => e.EMS_LONG_SHARES_LOT)
                .WillCascadeOnDelete(true);
        }
    }
}
