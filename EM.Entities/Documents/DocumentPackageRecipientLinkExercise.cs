using EM.Entities.Documents.Enums;
using EM.Entities.Exercises;

namespace EM.Entities.Documents
{
    public class DocumentPackageRecipientLinkExercise : DOCUMENT_PKG_RCPT_LINK
    {
        public override DocumentPackageRecipientLinkType DocumentPackageRecipientLinkType { get { return DocumentPackageRecipientLinkType.Exercise; } }
        public decimal EXERCISEID { get; set; }

        public virtual BS__EMS_STOCK_OPTION_EXERCISE BS__EMS_STOCK_OPTION_EXERCISE { get; set; }
    }
}
