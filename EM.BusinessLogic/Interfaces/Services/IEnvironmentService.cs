using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Services
{
    /// <summary>
    /// Manage environment specific information
    /// </summary>
    public interface IEnvironmentService
    {
        string GetEnvironmentUrl();
    }
}
