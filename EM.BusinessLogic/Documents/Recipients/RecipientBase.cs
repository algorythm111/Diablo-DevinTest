using EM.BusinessLogic.Interfaces.Services;
using EM.DTO.Documents.Enums;

namespace EM.BusinessLogic.Documents.Recipients
{
    public abstract class RecipientBase : IRecipient
    {
        public RecipientAuth Authentication { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public decimal? Id { get; set; }
        public string LastName { get; set; }
        public ushort RecipientIndex { get; set; }
        public ushort SignOrder { get; set; }
        public string Phone { get; set; }
        public RecipientRole Role { get; set; }
        public bool IsOptional { get; set; }

        public abstract decimal AddNew(IDocumentManagementService documentManagementService, decimal packageId, decimal userId);
        public abstract decimal Update(IDocumentManagementService documentManagementService, decimal packageId, decimal userId);

    }
}
