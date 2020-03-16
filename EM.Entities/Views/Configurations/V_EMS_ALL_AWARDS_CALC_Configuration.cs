using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Views.Configurations
{
    public class V_EMS_ALL_AWARDS_CALC_Configuration: EntityTypeConfiguration<V_EMS_ALL_AWARDS_CALCS>
    {
        public V_EMS_ALL_AWARDS_CALC_Configuration()
        {
            ToTable("V_EMS_ALL_AWARDS_CALCS");
        }
    }
}
