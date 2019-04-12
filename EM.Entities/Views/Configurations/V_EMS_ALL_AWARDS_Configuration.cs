using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Views.Configurations
{
    public class V_EMS_ALL_AWARDS_Configuration : EntityTypeConfiguration<V_EMS_ALL_AWARDS>
    {
        public V_EMS_ALL_AWARDS_Configuration()
        {
            ToTable("V_EMS_ALL_AWARDS");
        }
    }
}
