using EM.DTO.Documents.Enums;
using EM.Entities.Exercises;

namespace EM.Entities.Documents
{
    public class DocumentPackageRecipientLinkExercise : DOCUMENT_PKG_RCPT_LINK
    {
        public override RecipientLinkType RecipientLinkType { get { return RecipientLinkType.Exercise; } }
        public decimal EXERCISEID { get; set; }

        public virtual BS__EMS_STOCK_OPTION_EXERCISE BS__EMS_STOCK_OPTION_EXERCISE { get; set; }
    }
}
