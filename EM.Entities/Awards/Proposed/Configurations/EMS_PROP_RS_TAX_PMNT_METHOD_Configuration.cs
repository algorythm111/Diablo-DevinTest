using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Awards.Configurations
{
    public class EMS_PROP_RS_TAX_PMNT_METHOD_Configuration : EntityTypeConfiguration<EMS_PROP_RS_TAX_PMNT_METHOD>
    {
        public EMS_PROP_RS_TAX_PMNT_METHOD_Configuration()
        {
            Property(e => e.PROPOSEDPLANID)
            .HasPrecision(38, 0);


            Property(e => e.RESTRICTEDSTOCKTYPECODE)
            .IsUnicode(false);


            Property(e => e.TRANSACTIONTYPECODE)
            .IsUnicode(false);


            Property(e => e.DEFAULTPAYMENTMETHOD)
            .IsUnicode(false);


            Property(e => e.BACKUPPAYMENTMETHOD)
            .IsUnicode(false);


            Property(e => e.LASTMODUSERID)
            .HasPrecision(38, 0);


            Property(e => e.ALLOWPARTELECTION)
            .IsFixedLength()
            .IsUnicode(false);


            Property(e => e.ELECTIONPERIODOPENDAYS)
            .HasPrecision(38, 0);


            Property(e => e.ELECTIONPERIODCLOSEDAYS)
            .HasPrecision(38, 0);

            Property(e => e.PIUVESTINGTYPE)
            .IsFixedLength()
            .IsUnicode(false);


            HasMany(e => e.EMS_TAX_PAYMENT_METHOD_TYPE)
            .WithMany(e => e.EMS_PROP_RS_TAX_PMNT_METHOD)
            .Map(m => m.ToTable("EMS_P_RS_TAX_PMNT_METHOD_ALLOWED")
                .MapLeftKey(new[] { "PROPOSEDPLANID", "RESTRICTEDSTOCKTYPECODE", "TRANSACTIONTYPECODE", "PIUVESTINGTYPE" })
                .MapRightKey("TAXPAYMENTMETHODID"));
        }
    }
}
