using EM.BusinessLogic.Features.Enums;
using EM.Entities.Features;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.DataAccess.Interfaces
{
    public interface IFeatureDal
    {
        IQueryable<EMS_FEATURE> GetFeature(FeatureCode featureCode);
    }
}
