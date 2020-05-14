using EM.BusinessLogic.Documents.Enums;

namespace EM.BusinessLogic.Documents.Recipients
{
    public abstract class RecipientBase : IRecipient
    {
        public RecipientAuth Authentication { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public decimal? Id { get; set; }
        public string LastName { get; set; }
        public ushort Ordinal { get; set; }
        public string Phone { get; set; }
        public RecipientRole Role { get; set; }

    }
}
