using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Views.Configurations
{
    public class V_EMS_ALL_FX_RATES_CONFIGURATION : EntityTypeConfiguration<V_EMS_ALL_FX_RATES>
    {
        public V_EMS_ALL_FX_RATES_CONFIGURATION()
        {
            ToTable("V_EMS_ALL_FX_RATES");
        }
    }
}
