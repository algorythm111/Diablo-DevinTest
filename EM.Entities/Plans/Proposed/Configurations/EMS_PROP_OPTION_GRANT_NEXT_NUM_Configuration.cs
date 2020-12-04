using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Plans.Configurations
{
    public class EMS_PROP_OPTION_GRANT_NEXT_NUM_Configuration : EntityTypeConfiguration<EMS_PROP_OPTION_GRANT_NEXT_NUM>
    {
        public EMS_PROP_OPTION_GRANT_NEXT_NUM_Configuration()
        {
            Property(e => e.PROPOSEDPLANID)
                .HasPrecision(38, 0);

            Property(e => e.OPTIONTYPECODE)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.NEXTNUMBER)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
