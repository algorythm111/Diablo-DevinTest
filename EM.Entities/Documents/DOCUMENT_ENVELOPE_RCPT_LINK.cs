using EM.BusinessLogic.Documents.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Documents
{
    public class DOCUMENT_ENVELOPE_RCPT_LINK
    {
        public virtual decimal DOCUMENTENVELOPERCPTLINKID { get; set; }
        public virtual decimal DOCUMENTENVELOPERECIPIENTID { get; set; }
        /// <Remark>
        /// This property should be treated as SET only as it violates the logic separation between envelopes
        ///  and packages.The idea being that an envelope should be a snapshot in time of data with no way
        /// to safely return to original package recipient as package recipient can be updated
        /// after the fact. Not removing as AC is still in flux
        /// </Remark>
        [Obsolete]
        public virtual decimal DOCUMENTPACKAGERECIPIENTID { get; set; }
        public virtual RecipientLinkType RecipientLinkType { get; set; }
        public virtual decimal ENTITYLINKID { get; set; }

        public virtual DOCUMENT_ENVELOPE_RECIPIENT DOCUMENT_ENVELOPE_RECIPIENT { get; set; }
        [Obsolete]
        public virtual DOCUMENT_PACKAGE_RECIPIENT DOCUMENT_PACKAGE_RECIPIENT { get; set; }
    }
}
