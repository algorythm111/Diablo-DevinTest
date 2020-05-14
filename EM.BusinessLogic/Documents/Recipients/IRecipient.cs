using EM.BusinessLogic.Documents.Enums;

namespace EM.BusinessLogic.Documents.Recipients
{
    public interface IRecipient
    {
        RecipientAuth Authentication { get; set; }
        string Email { get; set; }
        string FirstName { get; set; }
        decimal? Id { get; set; }
        string LastName { get; set; }
        ushort Ordinal { get; set; }
        string Phone { get; set; }
        RecipientRole Role { get; set; }
    }
}
