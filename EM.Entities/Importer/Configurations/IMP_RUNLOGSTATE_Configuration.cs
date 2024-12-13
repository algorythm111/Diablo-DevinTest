using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Importer.Configurations
{
    public class IMP_RUNLOGSTATE_Configuration : EntityTypeConfiguration<IMP_RUNLOGSTATE>
    {
        public IMP_RUNLOGSTATE_Configuration()
        {
            Property(e => e.RUNLOGSTATEID)
                .HasPrecision(38, 0);

            Property(e => e.STATECODE)
            .IsUnicode(false);

            Property(e => e.DESCRIPTION)
            .IsUnicode(false);
        }
    }
}
