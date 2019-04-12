using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Awards.Configurations
{
    public class BS__EMS_OPTION_GRANT_NEXT_NUM_Configuration : EntityTypeConfiguration<BS__EMS_OPTION_GRANT_NEXT_NUM>
    {
        public BS__EMS_OPTION_GRANT_NEXT_NUM_Configuration()
        {
            Property(e => e.STOCKOPTIONPLANID)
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
