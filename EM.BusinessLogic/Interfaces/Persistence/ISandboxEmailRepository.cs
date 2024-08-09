using System.Threading;
using System.Threading.Tasks;
using EM.BusinessLogic.Notifications;

namespace EM.BusinessLogic.Interfaces
{
    public interface ISandboxEmailRepository
    {
        Task LogSandboxEmailAsync(RenderedEmail email, CancellationToken ct = default);
    }
}