using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Equityholders.Configurations
{
    public class EMS_OPTIONEE_USER_CODES_Configuration : EntityTypeConfiguration<EMS_OPTIONEE_USER_CODES>
    {
        public EMS_OPTIONEE_USER_CODES_Configuration()
        {
            Property(e => e.EQUITYHOLDERID)
                .HasPrecision(38, 0);

            Property(e => e.USERCODE1)
                .IsUnicode(false);

            Property(e => e.USERCODE2)
                .IsUnicode(false);

            Property(e => e.USERCODE3)
                .IsUnicode(false);

            Property(e => e.USERCODE4)
                .IsUnicode(false);

            Property(e => e.USERCODE5)
                .IsUnicode(false);

            Property(e => e.USERCODE6)
                .IsUnicode(false);

            Property(e => e.USERCODE7)
                .IsUnicode(false);

            Property(e => e.USERCODE8)
                .IsUnicode(false);

            Property(e => e.USERCODE9)
                .IsUnicode(false);

            Property(e => e.USERCODE10)
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            Property(e => e.USERCODE11)
                .IsUnicode(false);

            Property(e => e.USERCODE12)
                .IsUnicode(false);

        }
    }
}