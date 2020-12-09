using EM.DTO.Documents.Enums;
using System;

namespace EM.Entities.Documents
{
    public abstract class DOCUMENT_PKG_RCPT_LINK
    {
        public decimal DOCUMENTPKGRCPTLINKID { get; set; }
        public decimal DOCUMENTPACKAGERECIPIENTID { get; set; }
        public abstract RecipientLinkType RecipientLinkType { get; }
        public DateTime LASTMODDATETIME { get; set; }
        public decimal? LASTMODUSERID { get; set; }

        public virtual DocumentPackageRecipientDynamic DocumentPackageRecipentDynamic { get; set; }
    }
}
