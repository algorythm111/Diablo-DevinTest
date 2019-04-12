using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Lookups.Configurations
{
    public class BS__EMS_STATUS_CODE_LOOKUP_Configuration : EntityTypeConfiguration<BS__EMS_STATUS_CODE_LOOKUP>
    {
        public BS__EMS_STATUS_CODE_LOOKUP_Configuration()
        {
            Property(e => e.TABLENAME)
                .IsUnicode(false);

            Property(e => e.CODE)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.LABEL)
                .IsUnicode(false);

            Property(e => e.DESCRIPTION)
                .IsUnicode(false);

            Property(e => e.SORTORDER)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);


        }
    }
}
