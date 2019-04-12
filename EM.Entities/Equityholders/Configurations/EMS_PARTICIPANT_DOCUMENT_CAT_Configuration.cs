using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Equityholders.Configurations
{
    public class EMS_PARTICIPANT_DOCUMENT_CAT_Configuration : EntityTypeConfiguration<EMS_PARTICIPANT_DOCUMENT_CAT>
    {
        public EMS_PARTICIPANT_DOCUMENT_CAT_Configuration()
        {
            Property(e => e.CATEGORYID)
                .HasPrecision(38, 0);

            Property(e => e.CATEGORY)
                .IsUnicode(false);

            Property(e => e.PREFIX)
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            HasMany(e => e.EMS_PARTICIPANT_DOCUMENT)
                .WithRequired(e => e.EMS_PARTICIPANT_DOCUMENT_CAT)
                .WillCascadeOnDelete(false);
        }
    }
}
