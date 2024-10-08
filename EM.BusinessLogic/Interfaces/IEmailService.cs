using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using EM.BusinessLogic.Notifications;

namespace EM.BusinessLogic.Interfaces
{
    public interface IEmailService
    {
        Task<bool> SendEmailAsync(RenderedEmail email, CancellationToken ct = default);
        bool Authorize(HttpRequestHeaders headers, string payload);
        INotificationWebHookBodyReader GetBodyReader(string body);
    }
}
