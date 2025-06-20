using System.Data.Entity.ModelConfiguration; 

namespace EM.Entities.Equityholders.Configurations
{
    public class EMS_EQUITYHOLDER_FICA_TAX_AWARDS_Configurations : EntityTypeConfiguration<EMS_EQUITYHOLDER_FICA_TAX_AWARDS>
    {

        public EMS_EQUITYHOLDER_FICA_TAX_AWARDS_Configurations()
        {
             

            Property(e => e.EQUITYHOLDERID)
                .HasPrecision(38, 0);

            Property(e => e.AWARDTYPECODE)
                     .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                    .HasPrecision(38, 0);
        }
    }
}
