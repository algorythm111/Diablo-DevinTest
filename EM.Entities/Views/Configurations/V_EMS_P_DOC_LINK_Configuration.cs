using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Views.Configurations
{
    public class V_EMS_P_DOC_LINK_Configuration : EntityTypeConfiguration<V_EMS_P_DOC_LINK>
    {
        public V_EMS_P_DOC_LINK_Configuration()
        {
            ToTable("V_EMS_P_DOC_LINK");
        }
    }
}
