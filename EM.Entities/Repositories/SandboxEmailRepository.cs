using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Notifications;
using EM.Entities.Notifications;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Entities.Repositories
{
    public class SandboxEmailRepository : ISandboxEmailRepository
    {
        private readonly IOracleContext _context;

        public SandboxEmailRepository(IOracleContext context)
        {
            _context = context;
        }

        [Trace]
        public async Task LogSandboxEmailAsync(RenderedEmail email, CancellationToken ct = default)
        {
            if (email == null) throw new ArgumentNullException(nameof(email));

            var entity = new NOTIFICATION_EMAILSANDBOX
            {
                EMAILID = _context.GetSequence("seq_notification_emailsandbox").GetNextVal(),
                SENTAT = DateTime.Now, // TODO Use UTC?
                SENTFROM = email.From?.Address.Truncate(200),
                SENTTO = email.Tos == null ? null : string.Join(", ", email.Tos.Select(x => x.Address)).Truncate(200),
                EMAILBCC = email.Bccs == null ? null : string.Join(", ", email.Bccs.Select(x => x.Address)).Truncate(200),
                EMAILSUBJECT = email.Subject.Truncate(500),
                EMAILBODY = email.Body
            };
            _context.NOTIFICATION_EMAILSANDBOX.Add(entity);
            await _context.SaveChangesAsync(ct);
        }
    }
}
